using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public class CreateUserInputDTO : IInputDTO, IRequest<CreateUserOutputDTO>
    {
        public int EmployeeId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsDeveloper { get; set; }
    }
}
