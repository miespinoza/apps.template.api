using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeOutputDTO : IOutputDTO
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
