using Apps.Template.Api.Security.CurrentUser;
using Apps.Template.Api.Security.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace Apps.Template.Api.Security.Authorization
{
    /// <summary>
    /// Evalúa el <c>[HasPermission(a, b, c)]</c>: basta con uno (OR). Si no cumple, el framework
    /// responde 403 (ver <see cref="ApiAuthorizationResultHandler"/>), nunca 401.
    /// </summary>
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IPermissionService _permissionService;

        public PermissionHandler(ICurrentUserService currentUserService, IPermissionService permissionService)
        {
            _currentUserService = currentUserService;
            _permissionService = permissionService;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
                return;

            var cancellationToken = context.Resource is HttpContext httpContext
                ? httpContext.RequestAborted
                : CancellationToken.None;

            if (await _permissionService.HasAnyPermissionAsync(
                    _currentUserService.UserId.Value, requirement.Permissions, cancellationToken))
            {
                context.Succeed(requirement);
            }
        }
    }
}
