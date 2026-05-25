using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser
{
    public class CreateUserOutputDTO : IOutputDTO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string Username { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
