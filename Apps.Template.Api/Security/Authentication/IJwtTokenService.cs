using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Security.Authentication
{
    public interface IJwtTokenService
    {
        string GetJwtToken(UserEntity user);
        DateTime GetJwtExpiration();
    }
}
