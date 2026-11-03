using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Apps.Template.Api.Security.Authorization
{
    /// <summary>
    /// Responde el 401 y el 403 del framework con la forma de <see cref="BaseResponse{T}"/>, para que
    /// el front distinga por código: 401 (UNAUTHORIZED) cierra la sesión; 403 (FORBIDDEN) solo avisa.
    /// </summary>
    public class ApiAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
    {
        private readonly AuthorizationMiddlewareResultHandler _default = new();

        public async Task HandleAsync(
            RequestDelegate next,
            HttpContext context,
            AuthorizationPolicy policy,
            PolicyAuthorizationResult authorizeResult)
        {
            if (authorizeResult.Challenged)
            {
                await ErrorResponseWriter.WriteAsync(
                    context,
                    StatusCodes.Status401Unauthorized,
                    ErrorCodes.Unauthorized,
                    "Tu sesión no es válida o ya venció. Inicia sesión de nuevo.");
                return;
            }

            if (authorizeResult.Forbidden)
            {
                await ErrorResponseWriter.WriteAsync(
                    context,
                    StatusCodes.Status403Forbidden,
                    ErrorCodes.Forbidden,
                    "No tienes permiso para realizar esta acción. Solicita el acceso al administrador.");
                return;
            }

            await _default.HandleAsync(next, context, policy, authorizeResult);
        }
    }
}
