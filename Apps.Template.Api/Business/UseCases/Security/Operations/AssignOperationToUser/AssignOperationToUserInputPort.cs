using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public interface IAssignOperationToUserInputPort : IInputPort<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>
    {

    }
    public class AssignOperationToUserInputPort : IAssignOperationToUserInputPort
    {
        private readonly IUserService _userService;
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;
        private readonly IModuleOperationService _moduleOperationService;
        private readonly IUserPermissionService _userPermissionService;

        public AssignOperationToUserInputPort(
            IUserService userService,
            IModuleService moduleService,
            IOperationService operationService,
            IModuleOperationService moduleOperationService,
            IUserPermissionService userPermissionService)
        {
            _userService = userService;
            _moduleService = moduleService;
            _operationService = operationService;
            _moduleOperationService = moduleOperationService;
            _userPermissionService = userPermissionService;
        }

        public async Task<AssignOperationToUserOutputDTO> ExecuteAsync(AssignOperationToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var moduleCode = input.ModuleCode.Trim().ToUpper();
            var operationCode = input.OperationCode.Trim().ToUpper();

            if (!await _userService.ExistsByIdAsync(input.UserId, cancellationToken))
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El usuario indicado no existe.");
            }

            if (!await _moduleService.ExistsByCodeAsync(moduleCode, null, cancellationToken))
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El módulo indicado no existe.");
            }

            if (!await _operationService.ExistsByCodeAsync(operationCode, null, cancellationToken))
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "La operación indicada no existe.");
            }

            if (!await _moduleOperationService.ExistsAsync(moduleCode, operationCode, cancellationToken))
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "La operación no pertenece al módulo indicado.");
            }

            var userModule = await _userPermissionService.GetUserModuleAsync(
                input.UserId,
                moduleCode,
                cancellationToken);

            if (userModule is null || !userModule.IsActive)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El usuario no tiene asignado el módulo indicado.");
            }

            var current = await _userPermissionService.GetUserModuleOperationsAsync(
                input.UserId,
                moduleCode,
                operationCode,
                cancellationToken);

            if (input.Remove)
            {
                return await RemoveAsync(
                    input.UserId,
                    moduleCode,
                    operationCode,
                    current,
                    cancellationToken);
            }

            return await AddOrReactivateAsync(
                input.UserId,
                moduleCode,
                operationCode,
                current,
                cancellationToken);
        }

        private async Task<AssignOperationToUserOutputDTO> AddOrReactivateAsync(
        int userId,
        string moduleCode,
        string operationCode,
        UserModuleOperationEntity? current,
        CancellationToken cancellationToken)
        {
            if (current is not null && !current.IsDeleted)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "La operación ya está asignada al usuario.");
            }

            UserModuleOperationEntity saved;

            if (current is null)
            {
                var entity = new UserModuleOperationEntity
                {
                    UserId = userId,
                    ModuleCode = moduleCode,
                    OperationCode = operationCode,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    IsDeleted = false
                };

                saved = await _userPermissionService.SaveOperationToUserAsync(
                    entity,
                    cancellationToken);
            }
            else
            {
                current.IsActive = true;
                current.IsDeleted = false;
                current.UpdatedAt = DateTime.Now;

                saved = await _userPermissionService.UpdateOperationToUserAsync(
                    current,
                    cancellationToken);
            }

            return new AssignOperationToUserOutputDTO
            {
                UserId = saved.UserId,
                ModuleCode = saved.ModuleCode,
                OperationCode = saved.OperationCode,
                IsActive = saved.IsActive,
                Message = "Operación asignada al usuario correctamente."
            };
        }

        private async Task<AssignOperationToUserOutputDTO> RemoveAsync(
            int userId,
            string moduleCode,
            string operationCode,
            UserModuleOperationEntity? current,
            CancellationToken cancellationToken)
        {
            if (current is null)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "La operación no está asignada al usuario.");
            }

            if (!current.IsActive)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "La operación ya se encuentra removida del usuario.");
            }

            current.IsActive = false;
            current.IsDeleted = true;
            current.UpdatedAt = DateTime.Now;

            var saved = await _userPermissionService.UpdateOperationToUserAsync(
                current,
                cancellationToken);

            return new AssignOperationToUserOutputDTO
            {
                UserId = saved.UserId,
                ModuleCode = saved.ModuleCode,
                OperationCode = saved.OperationCode,
                IsActive = saved.IsActive,
                Message = "Operación removida del usuario correctamente."
            };
        }
    }
}
