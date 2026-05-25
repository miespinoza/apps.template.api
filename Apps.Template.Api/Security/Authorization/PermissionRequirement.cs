using Microsoft.AspNetCore.Authorization;
using System.Security;

namespace Apps.Template.Api.Security.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public IReadOnlyCollection<string> Permissions { get; }

        public PermissionRequirement(IEnumerable<string> permissions)
        {
            Permissions = [.. permissions];
        }
    }
}
