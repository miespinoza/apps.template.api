using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation
{
    public class SaveOperationValidator : IRequestValidator<SaveOperationInputDTO, SaveOperationOutputDTO>
    {
        public const int MaxCodeLength = 100;
        public const int MaxNameLength = 200;

        private readonly IOperationService _operationService;

        public SaveOperationValidator(IOperationService operationService)
        {
            _operationService = operationService;
        }

        public async Task<List<string>> ValidateAsync(SaveOperationInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();
            var code = PermissionRules.NormalizeCode(input.Code);
            var name = input.Name?.Trim() ?? string.Empty;
            var isEdit = input.Id is > 0;

            // 1. Campos, sin base de datos.
            if (code.Length == 0)
                errors.Add(SecurityMessages.OperationCodeRequired);
            else if (code.Length > MaxCodeLength)
                errors.Add(SecurityMessages.CodeTooLong("código de la operación", MaxCodeLength));
            else if (code.Contains('.'))
                // El punto separa MODULO.OPERACION en el permiso: dentro de un código lo rompería.
                errors.Add("El código de la operación no puede contener puntos.");

            if (name.Length == 0)
                errors.Add("El nombre de la operación es requerido.");
            else if (name.Length > MaxNameLength)
                errors.Add($"El nombre de la operación no puede tener más de {MaxNameLength} caracteres.");

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (isEdit)
            {
                var current = await _operationService.GetByIdAsync(input.Id!.Value, cancellationToken);
                if (current is null)
                {
                    errors.Add("La operación que intentas editar no existe.");
                    return errors;
                }

                // El código es la llave de los permisos ya asignados: cambiarlo los dejaría huérfanos.
                if (current.Code != code)
                    errors.Add("El código de una operación no se puede cambiar. Crea una operación nueva si necesitas otro código.");
            }
            else if (await _operationService.ExistsByCodeAsync(code, null, cancellationToken))
            {
                errors.Add($"Ya existe una operación con el código {code}.");
            }

            return errors;
        }
    }
}
