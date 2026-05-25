using Apps.Template.Api.Security.CurrentUser;
using Apps.Template.Api.Security.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace Apps.Template.Api.Security.Authorization
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IPermissionService _permissionService;

        public PermissionHandler(
            ICurrentUserService currentUserService,
            IPermissionService permissionService)
        {
            _currentUserService = currentUserService;
            _permissionService = permissionService;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, 
            PermissionRequirement requirement)
        {
            if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
                return;

            foreach (var permission in requirement.Permissions)
            {
                var hasPermission = await _permissionService.HasPermissionAsync(
                    _currentUserService.UserId.Value,
                    permission);

                if (hasPermission)
                {
                    context.Succeed(requirement);
                    return;
                }
            }
        }
    }
}
