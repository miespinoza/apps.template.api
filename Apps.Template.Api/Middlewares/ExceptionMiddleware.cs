using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Common.Logging;
using Apps.Template.Api.Common.Responses;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Apps.Template.Api.Middlewares
{
    /// <summary>
    /// Traduce las excepciones a <see cref="BaseResponse{T}"/> con su código HTTP. No hay try/catch en
    /// Controllers ni Interactors: todo termina aquí.
    /// </summary>
    public class ExceptionMiddleware
    {
        /// <summary>Tope del body que se guarda en la bitácora, para no llenar la tabla con cargas grandes.</summary>
        private const int MaxLoggedBodyLength = 8000;

        /// <summary>
        /// Propiedades cuyo valor nunca se guarda en la bitácora (se comparan sin distinguir mayúsculas
        /// y por contenido: "newPassword" también se oculta).
        /// </summary>
        private static readonly string[] SensitiveProperties =
            ["password", "credential", "token", "secret", "authorization"];

        private const string UnexpectedErrorMessage =
            "Ocurrió un error inesperado. Intenta de nuevo y, si el problema continúa, comunícate con soporte indicando el código de seguimiento.";

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IErrorLogService errorLogService)
        {
            // Permite releer el body si hay que guardarlo en la bitácora.
            context.Request.EnableBuffering();

            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // El cliente cerró la conexión: no hay a quién responder ni es un error de la API.
                _logger.LogInformation("Request cancelado por el cliente. TraceId: {TraceId}", context.TraceIdentifier);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, errorLogService);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception, IErrorLogService errorLogService)
        {
            var traceId = context.TraceIdentifier;
            var (statusCode, code) = Map(exception);

            string message;
            List<string> errors;
            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                // Solo lo inesperado va a la bitácora y como error. Ni el mensaje ni el tipo de la
                // excepción salen al cliente: con el traceId soporte encuentra el detalle en la bitácora.
                _logger.LogError(exception, "Excepción no controlada. TraceId: {TraceId}", traceId);
                await SaveErrorLogAsync(context, exception, traceId, errorLogService);
                message = UnexpectedErrorMessage;
                errors = [];
            }
            else
            {
                _logger.LogInformation("{ExceptionType} ({Code}). TraceId: {TraceId}", exception.GetType().Name, code, traceId);
                message = exception.Message;
                errors = [exception.GetType().Name];
            }

            if (context.Response.HasStarted)
            {
                _logger.LogWarning("La respuesta ya había empezado; no se pudo escribir el error. TraceId: {TraceId}", traceId);
                return;
            }

            context.Response.Clear();
            await ErrorResponseWriter.WriteAsync(context, statusCode, code, message, errors);
        }

        private static (int StatusCode, string Code) Map(Exception exception) => exception switch
        {
            BusinessException ex => (StatusCodes.Status400BadRequest, ex.Code),
            NotFoundException ex => (StatusCodes.Status404NotFound, ex.Code),
            ForbiddenException ex => (StatusCodes.Status403Forbidden, ex.Code),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, ErrorCodes.ValidationError),
            // Nunca 401 desde aquí: el 401 es solo de la sesión y lo resuelve la autenticación.
            _ => (StatusCodes.Status500InternalServerError, ErrorCodes.InternalError)
        };

        private async Task SaveErrorLogAsync(HttpContext context, Exception exception, string traceId, IErrorLogService errorLogService)
        {
            try
            {
                var request = new ErrorLogRequest
                {
                    TraceId = traceId,
                    Path = context.Request.Path,
                    Method = context.Request.Method,
                    ExceptionType = exception.GetType().FullName ?? exception.GetType().Name,
                    Message = exception.Message,
                    StackTrace = exception.ToString(),
                    RequestBody = await ReadSanitizedBodyAsync(context),
                    UserName = context.User?.Identity?.Name
                };

                // Sin el token del request: si el cliente ya se fue, igual se guarda el log.
                await errorLogService.SaveAsync(request, CancellationToken.None);
            }
            catch (Exception logException)
            {
                // Nunca romper la respuesta por fallar al guardar el log.
                _logger.LogError(logException, "No se pudo guardar la bitácora de errores. TraceId: {TraceId}", traceId);
            }
        }

        private static async Task<string?> ReadSanitizedBodyAsync(HttpContext context)
        {
            if (!context.Request.Body.CanSeek)
                return null;

            context.Request.Body.Position = 0;

            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            var rawBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (string.IsNullOrWhiteSpace(rawBody))
                return null;

            string body;
            try
            {
                var node = JsonNode.Parse(rawBody);
                Redact(node);
                body = node?.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) ?? string.Empty;
            }
            catch (JsonException)
            {
                // No es JSON (formulario, texto): no se puede ocultar por propiedad, así que no se guarda.
                body = "[body no JSON omitido]";
            }

            return body.Length > MaxLoggedBodyLength ? body[..MaxLoggedBodyLength] + "…" : body;
        }

        private static void Redact(JsonNode? node)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var property in obj.ToList())
                    {
                        if (SensitiveProperties.Any(s => property.Key.Contains(s, StringComparison.OrdinalIgnoreCase)))
                            obj[property.Key] = "***";
                        else
                            Redact(property.Value);
                    }
                    break;
                case JsonArray array:
                    foreach (var item in array)
                        Redact(item);
                    break;
            }
        }
    }
}
