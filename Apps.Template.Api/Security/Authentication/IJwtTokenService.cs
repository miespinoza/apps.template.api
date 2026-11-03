using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Security.Authentication
{
    /// <summary>Token emitido y su vencimiento (UTC), calculados una sola vez para que coincidan.</summary>
    public record JwtToken(string Token, DateTime ExpiresAt);

    public interface IJwtTokenService
    {
        JwtToken CreateToken(UserEntity user);
    }
}
