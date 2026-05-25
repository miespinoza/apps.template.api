using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.Login
{
    public class LoginInputDTO : IInputDTO, IRequest<LoginOutputDTO>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
