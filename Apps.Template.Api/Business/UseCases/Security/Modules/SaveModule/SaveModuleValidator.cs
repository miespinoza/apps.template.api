using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public class SaveModuleValidator : IRequestValidator<SaveModuleInputDTO, SaveModuleOutputDTO>
    {
        // Largos de las columnas (ModuleConfiguration).
        public const int MaxCodeLength = 100;
        public const int MaxNameLength = 200;
        public const int MaxTypeLength = 100;

        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;

        public SaveModuleValidator(IModuleService moduleService, IOperationService operationService)
        {
            _moduleService = moduleService;
            _operationService = operationService;
        }

        public async Task<List<string>> ValidateAsync(SaveModuleInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();
            var code = PermissionRules.NormalizeCode(input.Code);
            var parentCode = string.IsNullOrWhiteSpace(input.ParentCode) ? null : PermissionRules.NormalizeCode(input.ParentCode);
            var operationCodes = PermissionRules.NormalizeCodes(input.OperationCodes);
            var isEdit = input.Id is > 0;

            // 1. Campos, sin base de datos.
            if (code.Length == 0)
                errors.Add(SecurityMessages.ModuleCodeRequired);
            else if (code.Length > MaxCodeLength)
                errors.Add(SecurityMessages.CodeTooLong("código del módulo", MaxCodeLength));
            else if (code.Contains('.'))
                // El punto separa MODULO.OPERACION en el permiso: dentro de un código lo rompería.
                errors.Add("El código del módulo no puede contener puntos.");

            if (string.IsNullOrWhiteSpace(input.Name))
                errors.Add("El nombre del módulo es requerido.");
            else if (input.Name.Trim().Length > MaxNameLength)
                errors.Add($"El nombre del módulo no puede tener más de {MaxNameLength} caracteres.");

            if (string.IsNullOrWhiteSpace(input.Title))
                errors.Add("El título del módulo es requerido.");
            else if (input.Title.Trim().Length > MaxNameLength)
                errors.Add($"El título del módulo no puede tener más de {MaxNameLength} caracteres.");

            if (string.IsNullOrWhiteSpace(input.Type))
                errors.Add("El tipo del módulo es requerido.");
            else if (input.Type.Trim().Length > MaxTypeLength)
                errors.Add($"El tipo del módulo no puede tener más de {MaxTypeLength} caracteres.");

            if (input.Order < 0)
                errors.Add("El orden no puede ser menor a cero.");

            if (parentCode is not null && parentCode == code)
                errors.Add("El módulo no puede ser padre de sí mismo.");

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (isEdit)
            {
                var current = await _moduleService.GetByIdAsync(input.Id!.Value, cancellationToken);
                if (current is null)
                {
                    errors.Add("El módulo que intentas editar no existe.");
                    return errors;
                }

                // El código es la llave de los permisos ya asignados: cambiarlo los dejaría huérfanos.
                if (current.Code != code)
                    errors.Add("El código de un módulo no se puede cambiar. Crea un módulo nuevo si necesitas otro código.");
            }
            else if (await _moduleService.ExistsByCodeAsync(code, null, cancellationToken))
            {
                errors.Add($"Ya existe un módulo con el código {code}.");
            }

            if (parentCode is not null)
            {
                if (!await _moduleService.ExistsAsync(parentCode, cancellationToken))
                    errors.Add("El módulo padre indicado no existe.");
                else if (isEdit && await _moduleService.CreatesCycleAsync(code, parentCode, cancellationToken))
                    errors.Add("El módulo padre no puede ser uno de los submódulos de este módulo.");
            }

            if (operationCodes.Count > 0)
            {
                var existing = (await _operationService.GetActiveByCodesAsync(operationCodes, cancellationToken))
                    .Select(x => x.Code)
                    .ToHashSet();

                var unknown = operationCodes.Where(x => !existing.Contains(x)).ToList();
                if (unknown.Count > 0)
                    errors.Add($"Estas operaciones no existen o están inactivas: {string.Join(", ", unknown)}. Revisa el catálogo de operaciones.");
            }

            return errors;
        }
    }
}
