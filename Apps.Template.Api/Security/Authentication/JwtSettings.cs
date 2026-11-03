using System.ComponentModel.DataAnnotations;

namespace Apps.Template.Api.Security.Authentication
{
    /// <summary>
    /// Sección <c>JwtSettings</c>. La <see cref="SecretKey"/> nunca va en appsettings.json: en desarrollo
    /// con <c>dotnet user-secrets</c> y en los servidores con variables de entorno
    /// (<c>JwtSettings__SecretKey</c>). Se valida al arrancar.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>HMAC-SHA256 exige al menos 256 bits de clave.</summary>
        public const int MinSecretKeyBytes = 32;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Required]
        public string SecretKey { get; set; } = string.Empty;

        [Range(1, 1440)]
        public int ExpirationMinutes { get; set; } = 60;
    }
}
