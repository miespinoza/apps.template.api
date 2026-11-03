using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public interface ISaveModuleInputPort : IInputPort<SaveModuleInputDTO, SaveModuleOutputDTO>
    {
    }

    /// <summary>
    /// Crea o edita un módulo. <c>OperationCodes</c> es la lista completa de operaciones del módulo: lo
    /// que falta se agrega (o se reactiva si estaba borrado) y lo que sobra se da de baja lógica.
    /// Todo se guarda en una sola transacción.
    /// </summary>
    public class SaveModuleInputPort : ISaveModuleInputPort
    {
        private readonly IModuleService _moduleService;

        public SaveModuleInputPort(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        public async Task<SaveModuleOutputDTO> ExecuteAsync(SaveModuleInputDTO input, CancellationToken cancellationToken = default)
        {
            var isNew = input.Id is not > 0;
            var code = PermissionRules.NormalizeCode(input.Code);

            var entity = isNew
                ? new ModuleEntity { Code = code }
                // Puede haberse borrado entre la validación y aquí.
                : await _moduleService.GetByIdAsync(input.Id!.Value, cancellationToken)
                    ?? throw new NotFoundException("El módulo que intentas editar no existe.");

            entity.ParentCode = string.IsNullOrWhiteSpace(input.ParentCode) ? null : PermissionRules.NormalizeCode(input.ParentCode);
            entity.Name = input.Name.Trim();
            entity.Title = input.Title.Trim();
            entity.Subtitle = input.Subtitle?.Trim() ?? string.Empty;
            entity.Description = input.Description?.Trim() ?? string.Empty;
            entity.Icon = input.Icon?.Trim() ?? string.Empty;
            entity.Type = input.Type.Trim();
            entity.Url = input.Url?.Trim() ?? string.Empty;
            entity.Order = input.Order;
            entity.IsActive = input.IsActive;

            var current = isNew
                ? []
                : await _moduleService.GetModuleOperationsIncludingDeletedAsync(entity.Code, cancellationToken);

            var changes = PlanOperationChanges(entity.Code, current, PermissionRules.NormalizeCodes(input.OperationCodes));

            var saved = await _moduleService.SaveAsync(entity, changes, cancellationToken);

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
                Message = isNew ? "Módulo creado correctamente." : "Módulo actualizado correctamente."
            };
        }

        /// <summary>
        /// Pares que hay que guardar: nuevos, reactivados (estaban borrados o inactivos) y dados de baja.
        /// Los que ya están como se pidió no se tocan.
        /// </summary>
        private static List<ModuleOperationEntity> PlanOperationChanges(
            string moduleCode,
            IReadOnlyCollection<ModuleOperationEntity> current,
            IReadOnlyCollection<string> requested)
        {
            var changes = new List<ModuleOperationEntity>();
            var currentByCode = current.ToDictionary(x => x.OperationCode);

            foreach (var operationCode in requested)
            {
                if (!currentByCode.TryGetValue(operationCode, out var existing))
                {
                    changes.Add(new ModuleOperationEntity { ModuleCode = moduleCode, OperationCode = operationCode, IsActive = true });
                }
                else if (!existing.IsActive || existing.IsDeleted)
                {
                    // Reactivar en lugar de insertar: el índice único (ModuleCode, OperationCode) incluye las borradas.
                    existing.IsActive = true;
                    existing.IsDeleted = false;
                    changes.Add(existing);
                }
            }

            foreach (var existing in current.Where(x => !x.IsDeleted && !requested.Contains(x.OperationCode)))
            {
                existing.IsActive = false;
                existing.IsDeleted = true;
                changes.Add(existing);
            }

            return changes;
        }
    }
}
