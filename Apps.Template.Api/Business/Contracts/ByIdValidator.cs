namespace Apps.Template.Api.Business.Contracts
{
    public class ByIdValidator<TInput, TOutput> : IRequestValidator<TInput, TOutput>
        where TInput : ByIdInputDTO<TOutput>
        where TOutput : IOutputDTO
    {
        public Task<List<string>> ValidateAsync(
            TInput input,
            CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (input.Id <= 0)
                errors.Add("El Id es requerido.");

            return Task.FromResult(errors);
        }
    }
}
