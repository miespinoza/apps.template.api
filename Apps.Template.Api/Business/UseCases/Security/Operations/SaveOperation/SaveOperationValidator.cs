using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation
{
    public class SaveOperationValidator : IRequestValidator<SaveOperationInputDTO, SaveOperationOutputDTO>
    {
        public Task<List<string>> ValidateAsync(SaveOperationInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(input.Code))
                errors.Add("El código de la operación es requerido.");

            if (string.IsNullOrWhiteSpace(input.Name))
                errors.Add("El nombre de la operación es requerido.");

            return Task.FromResult(errors);
        }
    }
}
