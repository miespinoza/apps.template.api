using Apps.Template.Api.Security.Authentication;

namespace Apps.Template.Api.Security.CurrentUser
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId => GetIntClaim(JwtClaims.UserId);

        public int? EmployeeId => GetIntClaim(JwtClaims.EmployeeId);

        public string? Username => GetClaim(JwtClaims.Username);

        public bool IsDeveloper => GetBoolClaim(JwtClaims.IsDeveloper);

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?
                .User?
                .Identity?
                .IsAuthenticated ?? false;

        private string? GetClaim(string claimType)
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .Claims
                .FirstOrDefault(x => x.Type == claimType)?
                .Value;
        }

        private int? GetIntClaim(string claimType)
        {
            var value = GetClaim(claimType);

            return int.TryParse(value, out var result)
                ? result
                : null;
        }

        private bool GetBoolClaim(string claimType)
        {
            var value = GetClaim(claimType);

            return bool.TryParse(value, out var result) && result;
        }
    }
}
