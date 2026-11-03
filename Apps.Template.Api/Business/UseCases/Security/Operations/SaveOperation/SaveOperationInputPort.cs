using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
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
            var isNew = input.Id is not > 0;

            var entity = isNew
                ? new OperationEntity { Code = PermissionRules.NormalizeCode(input.Code) }
                // Puede haberse borrado entre la validación y aquí.
                : await _operationService.GetByIdAsync(input.Id!.Value, cancellationToken)
                    ?? throw new NotFoundException("La operación que intentas editar no existe.");

            entity.Name = input.Name.Trim();
            entity.IsActive = input.IsActive;

            var saved = await _operationService.SaveAsync(entity, cancellationToken);

            return new SaveOperationOutputDTO
            {
                Id = saved.Id,
                Code = saved.Code,
                Name = saved.Name,
                IsActive = saved.IsActive,
                Message = isNew ? "Operación creada correctamente." : "Operación actualizada correctamente."
            };
        }
    }
}
