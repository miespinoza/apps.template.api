using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public class SaveModuleValidator : IRequestValidator<SaveModuleInputDTO, SaveModuleOutputDTO>
    {
        public Task<List<string>> ValidateAsync(SaveModuleInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(input.Code))
                errors.Add("El código del módulo es requerido.");

            if (string.IsNullOrWhiteSpace(input.Name))
                errors.Add("El nombre del módulo es requerido.");

            if (string.IsNullOrWhiteSpace(input.Title))
                errors.Add("El título del módulo es requerido.");

            if (string.IsNullOrWhiteSpace(input.Type))
                errors.Add("El tipo del módulo es requerido.");

            if (input.Order < 0)
                errors.Add("El orden no puede ser menor a cero.");

            return Task.FromResult(errors);
        }
    }
}
