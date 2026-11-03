using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Apps.Template.Api.Common.Responses;
using Apps.Template.Api.Security.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apps.Template.Api.Controllers.RRHH
{
    /// <summary>Colaboradores. Área de ejemplo de la plantilla: reemplazar o borrar en el proyecto real.</summary>
    [Route("api/rh/employees")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        [HasPermission(Permissions.Employees.Create)]
        [HttpPost]
        public async Task<ActionResult<BaseResponse<CreateEmployeeOutputDTO>>> Create(
            [FromBody] CreateEmployeeInputDTO input,
            [FromServices] CreateEmployeeInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(input, cancellationToken);
            return Ok(BaseResponse<CreateEmployeeOutputDTO>.Ok(output, output.Message));
        }
    }
}
