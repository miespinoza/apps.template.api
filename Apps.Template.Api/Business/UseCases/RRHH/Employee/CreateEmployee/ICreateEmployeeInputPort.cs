using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee
{
    public interface ICreateEmployeeInputPort
        : IInputPort<CreateEmployeeInputDTO, CreateEmployeeOutputDTO>
    {
    }
}
