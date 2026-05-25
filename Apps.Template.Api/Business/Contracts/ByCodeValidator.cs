namespace Apps.Template.Api.Business.Contracts
{
    public class ByCodeValidator<TInput, TOutput> : IRequestValidator<TInput, TOutput>
        where TInput : ByCodeInputDTO<TOutput>
        where TOutput : IOutputDTO
    {
        public Task<List<string>> ValidateAsync(
            TInput input,
            CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(input.Code))
                errors.Add("El código es requerido.");

            return Task.FromResult(errors);
        }
    }
}
