using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public interface IAssignModuleToUserInputPort : IInputPort<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>
    {
    }

    /// <summary>
    /// Asigna (o quita, con <c>Remove</c>) una pantalla a un usuario. Quitarla también da de baja las
    /// operaciones del usuario sobre esa pantalla, en la misma transacción: sin la pantalla no conceden
    /// nada y, si se reasigna, deben volver a asignarse a propósito.
    /// </summary>
    public class AssignModuleToUserInputPort : IAssignModuleToUserInputPort
    {
        private readonly IUserPermissionService _userPermissionService;

        public AssignModuleToUserInputPort(IUserPermissionService userPermissionService)
        {
            _userPermissionService = userPermissionService;
        }

        public async Task<AssignModuleToUserOutputDTO> ExecuteAsync(AssignModuleToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var moduleCode = PermissionRules.NormalizeCode(input.ModuleCode);

            // Incluye la fila borrada: se reactiva en lugar de insertar otra (índice único UserId + ModuleCode).
            var userModule = await _userPermissionService.GetUserModuleIncludingDeletedAsync(input.UserId, moduleCode, cancellationToken)
                ?? new UserModuleEntity { UserId = input.UserId, ModuleCode = moduleCode };

            List<UserModuleOperationEntity> changedOperations = [];

            if (input.Remove)
            {
                userModule.IsActive = false;
                userModule.IsDeleted = true;

                changedOperations = await _userPermissionService.GetActiveUserModuleOperationsAsync(input.UserId, moduleCode, cancellationToken);
                foreach (var operation in changedOperations)
                {
                    operation.IsActive = false;
                    operation.IsDeleted = true;
                }
            }
            else
            {
                userModule.IsActive = true;
                userModule.IsDeleted = false;
            }

            await _userPermissionService.SaveUserModuleAsync(userModule, changedOperations, cancellationToken);

            return new AssignModuleToUserOutputDTO
            {
                UserId = userModule.UserId,
                ModuleCode = userModule.ModuleCode,
                IsActive = userModule.IsActive,
                Message = input.Remove
                    ? "Módulo quitado al usuario correctamente."
                    : "Módulo asignado al usuario correctamente."
            };
        }
    }
}
