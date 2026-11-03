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
    /// <summary>Catálogo de módulos y operaciones, y asignación de permisos a usuarios.</summary>
    [Route("api/security")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        #region Catálogo: alta y edición

        /// <summary>Crea o edita un módulo (con <c>id</c>) y fija la lista completa de sus operaciones.</summary>
        [HasPermission(Permissions.Modules.Create, Permissions.Modules.Edit)]
        [HttpPost("module")]
        public async Task<ActionResult<BaseResponse<SaveModuleOutputDTO>>> SaveModule(
            [FromBody] SaveModuleInputDTO input,
            [FromServices] SaveModuleInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(input, cancellationToken);
            return Ok(BaseResponse<SaveModuleOutputDTO>.Ok(output, output.Message));
        }

        /// <summary>Crea o edita (con <c>id</c>) una operación del catálogo.</summary>
        [HasPermission(Permissions.Operations.Create, Permissions.Operations.Edit)]
        [HttpPost("operation")]
        public async Task<ActionResult<BaseResponse<SaveOperationOutputDTO>>> SaveOperation(
            [FromBody] SaveOperationInputDTO input,
            [FromServices] SaveOperationInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(input, cancellationToken);
            return Ok(BaseResponse<SaveOperationOutputDTO>.Ok(output, output.Message));
        }

        #endregion

        #region Catálogo: consultas (las usan las pantallas de módulos, operaciones y permisos de usuario)

        [HasPermission(Permissions.Modules.View, Permissions.UserPermissions.View)]
        [HttpGet("modules/all")]
        public async Task<ActionResult<BaseResponse<GetAllModulesOutputDTO>>> GetAllModules(
            [FromServices] GetAllModulesInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(new EmptyInputDTO<GetAllModulesOutputDTO>(), cancellationToken);
            return Ok(BaseResponse<GetAllModulesOutputDTO>.Ok(output));
        }

        [HasPermission(Permissions.Modules.View, Permissions.UserPermissions.View)]
        [HttpGet("modules/hierarchy")]
        public async Task<ActionResult<BaseResponse<GetModulesHierarchyOutputDTO>>> GetModulesHierarchy(
            [FromServices] GetModulesHierarchyInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(new EmptyInputDTO<GetModulesHierarchyOutputDTO>(), cancellationToken);
            return Ok(BaseResponse<GetModulesHierarchyOutputDTO>.Ok(output));
        }

        /// <summary>Menú del usuario en sesión. Autoservicio: basta con tener sesión.</summary>
        [Authorize]
        [HttpGet("modules/hierarchy/logged")]
        public async Task<ActionResult<BaseResponse<GetModulesHierarchyOutputDTO>>> GetModulesHierarchyByUserLogged(
            [FromServices] GetModulesHierarchyByUserLoggedInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(new EmptyInputDTO<GetModulesHierarchyOutputDTO>(), cancellationToken);
            return Ok(BaseResponse<GetModulesHierarchyOutputDTO>.Ok(output));
        }

        // Va después de las rutas fijas "modules/all" y "modules/hierarchy" para que no las capture.
        [HasPermission(Permissions.Modules.View, Permissions.UserPermissions.View)]
        [HttpGet("modules/{code}")]
        public async Task<ActionResult<BaseResponse<GetModuleOutputDTO>>> GetModuleByCode(
            [FromRoute] string code,
            [FromServices] GetModuleByCodeInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(new ByCodeInputDTO<GetModuleOutputDTO> { Code = code }, cancellationToken);
            return Ok(BaseResponse<GetModuleOutputDTO>.Ok(output));
        }

        [HasPermission(Permissions.Operations.View, Permissions.Modules.View, Permissions.UserPermissions.View)]
        [HttpGet("operations/all")]
        public async Task<ActionResult<BaseResponse<GetAllOperationsOutputDTO>>> GetAllOperations(
            [FromServices] GetAllOperationsInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(new EmptyInputDTO<GetAllOperationsOutputDTO>(), cancellationToken);
            return Ok(BaseResponse<GetAllOperationsOutputDTO>.Ok(output));
        }

        #endregion

        #region Permisos de usuario

        /// <summary>Asigna una pantalla al usuario, o la quita con <c>remove: true</c> (también quita sus operaciones).</summary>
        [HasPermission(Permissions.UserPermissions.Edit)]
        [HttpPost("users/modules")]
        public async Task<ActionResult<BaseResponse<AssignModuleToUserOutputDTO>>> AssignModuleToUser(
            [FromBody] AssignModuleToUserInputDTO input,
            [FromServices] AssignModuleToUserInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(input, cancellationToken);
            return Ok(BaseResponse<AssignModuleToUserOutputDTO>.Ok(output, output.Message));
        }

        /// <summary>Asigna una operación de una pantalla al usuario, o la quita con <c>remove: true</c>.</summary>
        [HasPermission(Permissions.UserPermissions.Edit)]
        [HttpPost("users/modules/operations")]
        public async Task<ActionResult<BaseResponse<AssignOperationToUserOutputDTO>>> AssignOperationToUser(
            [FromBody] AssignOperationToUserInputDTO input,
            [FromServices] AssignOperationToUserInteractor interactor,
            CancellationToken cancellationToken)
        {
            var output = await interactor.HandleAsync(input, cancellationToken);
            return Ok(BaseResponse<AssignOperationToUserOutputDTO>.Ok(output, output.Message));
        }

        #endregion
    }
}
