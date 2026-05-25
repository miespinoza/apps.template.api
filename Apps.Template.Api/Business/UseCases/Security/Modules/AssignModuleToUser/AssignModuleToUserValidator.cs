using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public class AssignModuleToUserValidator
        : IRequestValidator<AssignModuleToUserInputDTO, AssignModuleToUserOutputDTO>
    {
        public Task<List<string>> ValidateAsync(AssignModuleToUserInputDTO input, 
            CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (input.UserId <= 0)
                errors.Add("El usuario es requerido.");

            if (string.IsNullOrWhiteSpace(input.ModuleCode))
                errors.Add("El código del módulo es requerido.");

            return Task.FromResult(errors);
        }
    }
}
