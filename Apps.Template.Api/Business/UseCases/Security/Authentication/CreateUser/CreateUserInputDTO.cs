using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    /// <summary>
    /// No recibe <c>IsDeveloper</c>: ese indicador salta todos los permisos y solo se cambia en la base.
    /// </summary>
    public class CreateUserInputDTO : IInputDTO, IRequest<CreateUserOutputDTO>
    {
        public int EmployeeId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
