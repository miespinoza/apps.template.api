using Apps.Template.Api.Business.Contracts;
using System.Security.Principal;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public class CreateEmployeeInputDTO : IInputDTO, IRequest<CreateEmployeeOutputDTO>
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
