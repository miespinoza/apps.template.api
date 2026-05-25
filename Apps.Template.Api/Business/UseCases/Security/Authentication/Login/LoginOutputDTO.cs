using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public class LoginOutputDTO : IOutputDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string Username { get; set; } = string.Empty;
        public bool IsDeveloper { get; set; }
    }
}
