using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public class AssignOperationToUserValidator : IRequestValidator<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>
    {
        public Task<List<string>> ValidateAsync(AssignOperationToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (input.UserId <= 0)
                errors.Add("El usuario es requerido.");

            if (string.IsNullOrWhiteSpace(input.ModuleCode))
                errors.Add("El código del módulo es requerido.");

            if (string.IsNullOrWhiteSpace(input.OperationCode))
                errors.Add("El código de la operación es requerido.");

            return Task.FromResult(errors);
        }
    }
}
