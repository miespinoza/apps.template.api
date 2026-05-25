using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Implementations.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public interface ISaveModuleInputPort : IInputPort<SaveModuleInputDTO, SaveModuleOutputDTO>
    {

    }
    public class SaveModuleInputPort : ISaveModuleInputPort
    {
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;
        private readonly IModuleOperationService _moduleOperationService;

        public SaveModuleInputPort(IModuleService moduleService, IOperationService operationService,
            IModuleOperationService moduleOperationService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
            _moduleOperationService = moduleOperationService;
        }
        public async Task<SaveModuleOutputDTO> ExecuteAsync(SaveModuleInputDTO input, CancellationToken cancellationToken = default)
        {
            var normalizedCode = input.Code.Trim().ToUpper();

            var normalizedParentCode = string.IsNullOrWhiteSpace(input.ParentCode)
                ? null
                : input.ParentCode.Trim().ToUpper();

            var isNew = !input.Id.HasValue || input.Id.Value <= 0;

            var existsCode = await _moduleService.ExistsByCodeAsync(
                normalizedCode,
                input.Id,
                cancellationToken);

            if (existsCode)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "Ya existe un módulo con ese código.");
            }

            if (!string.IsNullOrWhiteSpace(normalizedParentCode))
            {
                if (normalizedParentCode == normalizedCode)
                {
                    throw new BusinessException(
                        ErrorCodes.ValidationError,
                        "El módulo no puede ser padre de sí mismo.");
                }

                var parentExists = await _moduleService.ExistsByCodeAsync(
                    normalizedParentCode,
                    null,
                    cancellationToken);

                if (!parentExists)
                {
                    throw new BusinessException(
                        ErrorCodes.ValidationError,
                        "El módulo padre indicado no existe.");
                }
            }

            var validOperations = input.OperationCodes.Any()
                ? await _operationService.GetOperationsByCodes(input.OperationCodes, cancellationToken)
                : new List<OperationEntity>();

            var validOperationCodes = validOperations
                .Select(x => x.Code.Trim().ToUpper())
                .ToHashSet();

            var invalidOperationCodes = input.OperationCodes
                .Where(x => !validOperationCodes.Contains(x))
                .ToList();

            ModuleEntity entity;

            if (isNew)
            {
                entity = new ModuleEntity
                {
                    Code = normalizedCode,
                    CreatedAt = DateTime.Now,
                    IsDeleted = false
                };
            }
            else
            {
                entity = await _moduleService.GetByIdAsync(input.Id!.Value, cancellationToken)
                    ?? throw new NotFoundException("No se encontró el módulo.");

                entity.UpdatedAt = DateTime.Now;
            }

            entity.ParentCode = normalizedParentCode;
            entity.Name = input.Name.Trim();
            entity.Title = input.Title.Trim();
            entity.Subtitle = input.Subtitle?.Trim() ?? string.Empty;
            entity.Description = input.Description?.Trim() ?? string.Empty;
            entity.Icon = input.Icon?.Trim() ?? string.Empty;
            entity.Type = input.Type.Trim();
            entity.Url = input.Url?.Trim() ?? string.Empty;
            entity.Order = input.Order;
            entity.IsActive = input.IsActive;

            var saved = await _moduleService.SaveAsync(entity, cancellationToken);

            var currentModuleOperations = await _moduleOperationService
                .GetByModuleCodeAsync(saved.Code, cancellationToken);

            var currentOperationCodes = currentModuleOperations
                .Select(x => x.OperationCode.Trim().ToUpper())
                .ToHashSet();

            var operationCodesToAdd = validOperationCodes
                .Where(x => !currentOperationCodes.Contains(x))
                .ToList();

            var moduleOperationsToRemove = currentModuleOperations
                .Where(x => !validOperationCodes.Contains(x.OperationCode.Trim().ToUpper()))
                .ToList();

            foreach (var operationCode in operationCodesToAdd)
            {
                await _moduleOperationService.CreateAsync(new ModuleOperationEntity
                {
                    ModuleCode = saved.Code,
                    OperationCode = operationCode,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsDeleted = false
                }, cancellationToken);
            }

            foreach (var moduleOperation in moduleOperationsToRemove)
            {
                await _moduleOperationService.DeleteAsync(moduleOperation, cancellationToken);
            }


            return new SaveModuleOutputDTO
            {
                Id = saved.Id,
                Code = saved.Code,
                ParentCode = saved.ParentCode,
                Name = saved.Name,
                Title = saved.Title,
                Subtitle = saved.Subtitle,
                Description = saved.Description,
                Icon = saved.Icon,
                Type = saved.Type,
                Url = saved.Url,
                Order = saved.Order,
                IsActive = saved.IsActive,
                InvalidOperationCodes = invalidOperationCodes,
                Message = isNew
                    ? "Módulo creado correctamente."
                    : "Módulo actualizado correctamente."
            };
        }
    }
}
