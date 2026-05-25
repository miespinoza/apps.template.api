using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public interface IAssignModuleToUserInputPort : IInputPort<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>
    {

    }
    public class AssignModuleToUserInputPort : IAssignModuleToUserInputPort
    {
        private readonly IUserService _userService;
        private readonly IModuleService _moduleService;
        private readonly IUserPermissionService _userPermissionService;

        public AssignModuleToUserInputPort(
            IUserService userService,
            IModuleService moduleService,
            IUserPermissionService userPermissionService)
        {
            _userService = userService;
            _moduleService = moduleService;
            _userPermissionService = userPermissionService;
        }

        public async Task<AssignModuleToUserOutputDTO> ExecuteAsync(AssignModuleToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var moduleCode = input.ModuleCode.Trim().ToUpper();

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

            var current = await _userPermissionService.GetUserModuleAsync(
                input.UserId,
                moduleCode,
                cancellationToken);

            if (input.Remove)
            {
                return await RemoveAsync(
                    input.UserId,
                    moduleCode,
                    current,
                    cancellationToken);
            }

            return await AddOrReactivateAsync(
                input.UserId,
                moduleCode,
                current,
                cancellationToken);
        }

        private async Task<AssignModuleToUserOutputDTO> AddOrReactivateAsync(int userId, string moduleCode,
            UserModuleEntity? current,
            CancellationToken cancellationToken)
        {
            if (current is not null && current.IsActive)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El módulo ya está asignado al usuario.");
            }

            UserModuleEntity saved;

            if (current is null)
            {
                var entity = new UserModuleEntity
                {
                    UserId = userId,
                    ModuleCode = moduleCode,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    IsDeleted = false
                };

                saved = await _userPermissionService.SaveModuleToUserAsync(entity, cancellationToken);
            }
            else
            {
                current.IsActive = true;
                current.IsDeleted = false;
                current.UpdatedAt = DateTime.Now;

                saved = await _userPermissionService.UpdateModuleToUserAsync(current, cancellationToken);
            }

            return new AssignModuleToUserOutputDTO
            {
                UserId = saved.UserId,
                ModuleCode = saved.ModuleCode,
                IsActive = saved.IsActive,
                Message = "Módulo asignado al usuario correctamente."
            };
        }

        private async Task<AssignModuleToUserOutputDTO> RemoveAsync(int userId, string moduleCode, UserModuleEntity? current,
            CancellationToken cancellationToken)
        {
            if (current is null)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El módulo no está asignado al usuario.");
            }

            if (current.IsDeleted)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El módulo ya se encuentra removido del usuario.");
            }

            current.IsDeleted = true;
            current.UpdatedAt = DateTime.Now;

            var saved = await _userPermissionService.UpdateModuleToUserAsync(
                current,
                cancellationToken);

            return new AssignModuleToUserOutputDTO
            {
                UserId = saved.UserId,
                ModuleCode = saved.ModuleCode,
                IsActive = saved.IsActive,
                Message = "Módulo removido del usuario correctamente."
            };
        }
    }
}
