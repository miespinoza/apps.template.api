using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleByCode;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy;
using Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchyByUserLogged;
using Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule;
using Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser;
using Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations;
using Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation;
using Apps.Template.Api.Common.Responses;
using Apps.Template.Api.Security.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apps.Template.Api.Controllers.Security
{
    [Route("api/security")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        /// <summary>
        /// Crea un modulo y sus operaciones 
        /// </summary>
        /// <param name="interactor"></param>
        /// <param name="input"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess, Permissions.Modules.Create)]
        [HttpPost("module")]
        public async Task<IActionResult> CreateModule([FromServices] SaveModuleInteractor interactor, 
            [FromBody] SaveModuleInputDTO input,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input,
                cancellationToken);

            return Ok(BaseResponse<SaveModuleOutputDTO>.Ok(
                output,output.Message));
        }

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess, Permissions.Operations.Create)]
        [HttpPost("operation")]
        public async Task<IActionResult> CreateOperation([FromServices] SaveOperationInteractor interactor,
            [FromBody] SaveOperationInputDTO input, 
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input,
                cancellationToken);

            return Ok(BaseResponse<SaveOperationOutputDTO>.Ok(
                output,output.Message));
        }

        #region Catalogos para el front que le permite sabes que mandar en los endpoints de asignacion

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess)]
        [HttpGet("modules/all")]
        public async Task<IActionResult> GetAllModules([FromServices] GetAllModulesInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                new EmptyInputDTO<GetAllModulesOutputDTO>(),
                cancellationToken);

            return Ok(BaseResponse<GetAllModulesOutputDTO>.Ok(output));
        }

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess)]
        [HttpGet("modules/{code}")]
        public async Task<IActionResult> GetModuleByCode([FromServices] GetModuleByCodeInteractor interactor, [FromRoute] string code,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                new ByCodeInputDTO<GetModuleOutputDTO>()
                {
                    Code = code
                },
                cancellationToken);

            return Ok(BaseResponse<GetModuleOutputDTO>.Ok(output));
        }

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess)]
        [HttpGet("operations/all")]
        public async Task<IActionResult> GetAllOperations([FromServices] GetAllOperationsInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                new EmptyInputDTO<GetAllOperationsOutputDTO>(), 
                cancellationToken);

            return Ok(BaseResponse<GetAllOperationsOutputDTO>.Ok(output));
        }

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess)]
        [HttpGet("modules/hierarchy")]
        public async Task<IActionResult> GetModulesHierarchy([FromServices] GetModulesHierarchyInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                new EmptyInputDTO<GetModulesHierarchyOutputDTO>(),
                cancellationToken);

            return Ok(BaseResponse<GetModulesHierarchyOutputDTO>.Ok(output));
        }

        [Authorize]
        [HasPermission(Permissions.Admin.FullAccess)]
        [HttpGet("modules/hierarchy/logged")]
        public async Task<IActionResult> GetModulesHerarchyByUserLogged([FromServices] GetModulesHierarchyByUserLoggedInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                new EmptyInputDTO<GetModulesHierarchyOutputDTO>(),
                cancellationToken);

            return Ok(BaseResponse<GetModulesHierarchyOutputDTO>.Ok(output));
        }

        #endregion Fin catalogos para el front que le permite sabes que mandar en los endpoints de asignacion

        #region Controllers de asignacion 
        [Authorize]
        [HasPermission(Permissions.UserPermissions.AssignModule)]
        [HttpPost("users/modules")]
        public async Task<IActionResult> AssignModuleToUser([FromServices] AssignModuleToUserInteractor interactor, [FromBody] AssignModuleToUserInputDTO input, 
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input, cancellationToken);

            return Ok(BaseResponse<AssignModuleToUserOutputDTO>.Ok(output));
        }

        [Authorize]
        [HasPermission(Permissions.UserPermissions.AssignModule)]
        [HttpPost("users/modules/operations")]
        public async Task<IActionResult> AssignOperationsToUser([FromServices] AssignOperationToUserInteractor interactor, [FromBody] AssignOperationToUserInputDTO input,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(
                input, cancellationToken);

            return Ok(BaseResponse<AssignOperationToUserOutputDTO>.Ok(output));
        }
        #endregion Fin controllers de asignacion
    }
}
