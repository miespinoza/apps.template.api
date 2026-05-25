using Apps.Template.Api.Business.UseCases.Security.Authentication.CreateUser;
using Apps.Template.Api.Business.UseCases.Security.Authentication.Login;
using Apps.Template.Api.Common.Responses;
using Apps.Template.Api.Security.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apps.Template.Api.Controllers.Security
{
    [Route("api/security/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<BaseResponse<LoginOutputDTO>>> Login([FromServices] LoginInteractor interactor,
            [FromBody] LoginInputDTO input,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input,
                cancellationToken);

            return Ok(BaseResponse<LoginOutputDTO>.Ok(
                output,
                "Autenticación realizada correctamente."));
        }

        [HasPermission(Permissions.Users.Create)]
        [HttpPost]
        public async Task<ActionResult<BaseResponse<CreateUserOutputDTO>>> Create([FromServices] CreateUserInteractor interactor,
            [FromBody] CreateUserInputDTO input,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input,
                cancellationToken);

            return Ok(BaseResponse<CreateUserOutputDTO>.Ok(
                output,
                "Usuario creado correctamente."));
        }
    }
}
