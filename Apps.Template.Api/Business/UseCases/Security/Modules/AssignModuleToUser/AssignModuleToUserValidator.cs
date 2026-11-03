using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public class AssignModuleToUserValidator : IRequestValidator<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>
    {
        private readonly IUserService _userService;
        private readonly IModuleService _moduleService;
        private readonly IUserPermissionService _userPermissionService;

        public AssignModuleToUserValidator(
            IUserService userService,
            IModuleService moduleService,
            IUserPermissionService userPermissionService)
        {
            _userService = userService;
            _moduleService = moduleService;
            _userPermissionService = userPermissionService;
        }

        public async Task<List<string>> ValidateAsync(AssignModuleToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();
            var moduleCode = PermissionRules.NormalizeCode(input.ModuleCode);

            // 1. Campos, sin base de datos.
            if (input.UserId <= 0)
                errors.Add(SecurityMessages.UserRequired);

            if (moduleCode.Length == 0)
                errors.Add(SecurityMessages.ModuleCodeRequired);

            if (errors.Count > 0)
                return errors;

            // 2. Reglas que consultan la base.
            if (!await _userService.ExistsByIdAsync(input.UserId, cancellationToken))
                errors.Add(SecurityMessages.UserNotFound);

            if (!await _moduleService.ExistsAsync(moduleCode, cancellationToken))
                errors.Add(SecurityMessages.ModuleNotFound);

            if (errors.Count > 0)
                return errors;

            var isAssigned = await _userPermissionService.IsModuleAssignedAsync(input.UserId, moduleCode, cancellationToken);

            if (input.Remove && !isAssigned)
                errors.Add("El usuario no tiene asignado este módulo, no hay nada que quitar.");
            else if (!input.Remove && isAssigned)
                errors.Add("El usuario ya tiene asignado este módulo.");

            return errors;
        }
    }
}
