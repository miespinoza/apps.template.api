using Microsoft.AspNetCore.Authorization;

namespace Apps.Template.Api.Security.Authorization
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(params string[] permissions)
        {
            Policy = $"{PermissionPolicyProvider.PolicyPrefix}{string.Join(",", permissions)}";
        }
    }
}
