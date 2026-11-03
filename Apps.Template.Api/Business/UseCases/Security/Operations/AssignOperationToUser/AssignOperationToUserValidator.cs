using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public class AssignOperationToUserValidator : IRequestValidator<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>
    {
        private readonly IUserService _userService;
        private readonly IModuleService _moduleService;
        private readonly IOperationService _operationService;
        private readonly IModuleOperationService _moduleOperationService;
        private readonly IUserPermissionService _userPermissionService;

        public AssignOperationToUserValidator(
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

        public async Task<List<string>> ValidateAsync(AssignOperationToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();
            var moduleCode = PermissionRules.NormalizeCode(input.ModuleCode);
            var operationCode = PermissionRules.NormalizeCode(input.OperationCode);

            // 1. Campos, sin base de datos.
            if (input.UserId <= 0)
                errors.Add(SecurityMessages.UserRequired);

            if (moduleCode.Length == 0)
                errors.Add(SecurityMessages.ModuleCodeRequired);

            if (operationCode.Length == 0)
                errors.Add(SecurityMessages.OperationCodeRequired);

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (!await _userService.ExistsByIdAsync(input.UserId, cancellationToken))
                errors.Add(SecurityMessages.UserNotFound);

            if (!await _moduleService.ExistsAsync(moduleCode, cancellationToken))
                errors.Add(SecurityMessages.ModuleNotFound);

            if (!await _operationService.ExistsAsync(operationCode, cancellationToken))
                errors.Add(SecurityMessages.OperationNotFound);

            if (errors.Count > 0)
                return errors;

            var isAssigned = await _userPermissionService.IsOperationAssignedAsync(input.UserId, moduleCode, operationCode, cancellationToken);

            // Quitar no exige nada más: debe poder limpiarse aunque el catálogo o la pantalla ya no estén.
            if (input.Remove)
            {
                if (!isAssigned)
                    errors.Add("El usuario no tiene asignada esta operación, no hay nada que quitar.");

                return errors;
            }

            if (!await _moduleOperationService.ExistsActiveAsync(moduleCode, operationCode, cancellationToken))
            {
                errors.Add($"La operación {operationCode} no pertenece al módulo {moduleCode}. Agrégala primero al módulo.");
                return errors;
            }

            if (!await _userPermissionService.IsModuleAssignedAsync(input.UserId, moduleCode, cancellationToken))
                errors.Add("El usuario no tiene asignado el módulo. Asigna primero el módulo y después sus operaciones.");
            else if (isAssigned)
                errors.Add("El usuario ya tiene asignada esta operación.");

            return errors;
        }
    }
}
