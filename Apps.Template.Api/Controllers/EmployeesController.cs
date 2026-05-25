using Apps.Template.Api.Business.UseCases.RRHH.Employee.CreateEmployee;
using Apps.Template.Api.Common.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Apps.Template.Api.Controllers
{
    [Route("api/rh/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly CreateEmployeeInteractor _createEmployeeInteractor;

        public EmployeesController(CreateEmployeeInteractor createEmployeeInteractor)
        {
            _createEmployeeInteractor = createEmployeeInteractor;
        }

        [HttpPost("Create")]
        public async Task<ActionResult<BaseResponse<CreateEmployeeOutputDTO>>> Create(
        [FromBody] CreateEmployeeInputDTO input,
        CancellationToken cancellationToken)
        {
            var output = await _createEmployeeInteractor.HandleAsync(
                input,
                cancellationToken);

            return Ok(BaseResponse<CreateEmployeeOutputDTO>.Ok(output));
        }
    }
}
