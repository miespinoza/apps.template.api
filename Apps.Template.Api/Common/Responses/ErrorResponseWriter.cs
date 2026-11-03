using System.Text.Encodings.Web;
using System.Text.Json;

namespace Apps.Template.Api.Common.Responses
{
    /// <summary>
    /// Escribe un error con la forma de <see cref="BaseResponse{T}"/>. Lo usan el middleware de
    /// excepciones y el manejador de autorización, para que el 401/403 del framework llegue al front
    /// con el mismo formato y su código.
    /// </summary>
    public static class ErrorResponseWriter
    {
        // Mismas opciones que MVC (camelCase y acentos sin escapar), para que todas las respuestas se vean igual.
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static Task WriteAsync(
            HttpContext context,
            int statusCode,
            string code,
            string message,
            List<string>? errors = null)
        {
            var error = ErrorResponse.Create(code, message, errors, context.TraceIdentifier);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(BaseResponse<object>.Fail(error), JsonOptions),
                context.RequestAborted);
        }
    }
}
