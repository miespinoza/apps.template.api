using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;
using Apps.Template.Api.Common.Logging;
using Apps.Template.Api.Common.Responses;
using System.Text;
using System.Text.Json;

namespace Apps.Template.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IErrorLogService errorLogService)
        {
            context.Request.EnableBuffering();
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, errorLogService);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception,
            IErrorLogService errorLogService)
        {
            var traceId = context.TraceIdentifier;

            _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);

            await SaveErrorLogAsync(context, exception, traceId, errorLogService);

            var statusCode = GetStatusCode(exception);
            var errorCode = GetErrorCode(exception);

            var error = new ErrorResponse
            {
                Code = errorCode,
                Message = exception.Message,
                TraceId = traceId,
                Errors = new List<string>
            {
                exception.GetType().Name
            }
            };

            var response = BaseResponse<object>.Fail(error);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BusinessException => StatusCodes.Status400BadRequest,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        private static string GetErrorCode(Exception exception)
        {
            return exception switch
            {
                NotFoundException ex => ex.Code,
                BusinessException ex => ex.Code,
                UnauthorizedAccessException => "UNAUTHORIZED",
                _ => ErrorCodes.InternalError
            };
        }

        private static async Task SaveErrorLogAsync(
            HttpContext context,
            Exception exception,
            string traceId,
            IErrorLogService errorLogService)
        {
            try
            {
                var requestBody = await ReadRequestBodyAsync(context);

                var request = new ErrorLogRequest
                {
                    TraceId = traceId,
                    Path = context.Request.Path,
                    Method = context.Request.Method,
                    ExceptionType = exception.GetType().FullName 
                        ?? exception.GetType().Name,
                    Message = exception.Message,
                    StackTrace = exception.StackTrace,
                    RequestBody = requestBody,
                    UserName = context.User?.Identity?.Name
                };

                await errorLogService.SaveAsync(request);
            }
            catch
            {
                // Nunca romper la respuesta por fallar al guardar el log.
            }
        }

        private static async Task<string?> ReadRequestBodyAsync(HttpContext context)
        {
            try
            {
                context.Request.EnableBuffering();

                context.Request.Body.Position = 0;

                using var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true);

                var rawBody = await reader.ReadToEndAsync();

                context.Request.Body.Position = 0;

                if (string.IsNullOrWhiteSpace(rawBody))
                    return null;

                try
                {
                    // Si ya viene como JSON válido, lo normaliza.
                    var jsonObject = JsonSerializer.Deserialize<object>(rawBody);

                    return JsonSerializer.Serialize(
                        jsonObject,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                }
                catch
                {
                    // Si no es JSON válido, lo encapsula.
                    return JsonSerializer.Serialize(
                        new
                        {
                            RawBody = rawBody
                        },
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
