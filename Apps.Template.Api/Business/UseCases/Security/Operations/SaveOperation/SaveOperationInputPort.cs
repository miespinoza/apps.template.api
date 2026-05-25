using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule;
using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation
{
    public interface ISaveOperationInputPort : IInputPort<SaveOperationInputDTO, SaveOperationOutputDTO>
    {

    }
    public class SaveOperationInputPort : ISaveOperationInputPort
    {
        private readonly IOperationService _operationService;

        public SaveOperationInputPort(IOperationService operationService)
        {
            _operationService = operationService;
        }
        public async Task<SaveOperationOutputDTO> ExecuteAsync(SaveOperationInputDTO input, CancellationToken cancellationToken = default)
        {
            var normalizedCode = input.Code.Trim().ToUpper();

            var existsCode = await _operationService.ExistsByCodeAsync(
                normalizedCode,
                input.Id,
                cancellationToken);

            if (existsCode)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "Ya existe una operación con ese código.");
            }

            OperationEntity entity;
            var isNew = !input.Id.HasValue || input.Id.Value <= 0;

            if (isNew)
            {
                entity = new OperationEntity
                {
                    Code = normalizedCode,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };
            }
            else
            {
                entity = await _operationService.GetByIdAsync(
                    input.Id!.Value,
                    cancellationToken)
                    ?? throw new NotFoundException("No se encontró la operación.");

                entity.UpdatedAt = DateTime.UtcNow;
            }

            entity.Name = input.Name.Trim();
            entity.IsActive = input.IsActive;

            var saved = await _operationService.SaveAsync(entity, cancellationToken);

            return new SaveOperationOutputDTO
            {
                Id = saved.Id,
                Code = saved.Code,
                Name = saved.Name,
                IsActive = saved.IsActive,
                Message = isNew
                    ? "Operación creada correctamente."
                    : "Operación actualizada correctamente."
            };
        }
    }
}
