using Apps.Template.Api.Common.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Apps.Template.Api.Common.Responses
{
    /// <summary>
    /// Reemplaza el 400 automático de <c>[ApiController]</c> (ProblemDetails, en inglés) por un
    /// <see cref="BaseResponse{T}"/> con VALIDATION_ERROR. Se dispara cuando el body no es JSON válido o
    /// un campo no tiene el tipo esperado; las reglas de negocio las valida el Validator del caso de uso.
    /// </summary>
    public static class InvalidModelStateResponse
    {
        public static IActionResult Create(ActionContext context)
        {
            // Las claves llegan como "$.username" o "input"; al usuario solo le sirven los campos.
            var fields = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .Select(x => x.Key.StartsWith("$.") ? x.Key[2..] : x.Key)
                .Where(x => x.Length > 0 && x != "$" && !x.Equals("input", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();

            var message = fields.Count > 0
                ? $"La solicitud no tiene el formato esperado. Revisa estos campos: {string.Join(", ", fields)}."
                : "La solicitud no tiene el formato esperado o viene vacía.";

            var error = ErrorResponse.Create(ErrorCodes.ValidationError, message, fields, context.HttpContext.TraceIdentifier);

            return new BadRequestObjectResult(BaseResponse<object>.Fail(error));
        }
    }
}
