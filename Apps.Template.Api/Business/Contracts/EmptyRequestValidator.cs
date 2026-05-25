namespace Apps.Template.Api.Business.Contracts
{
    public class EmptyRequestValidator<TInputDTO, TOutputDTO>
        : IRequestValidator<TInputDTO, TOutputDTO>
        where TInputDTO : IRequest<TOutputDTO>
        where TOutputDTO : IOutputDTO
    {
        public Task<List<string>> ValidateAsync(TInputDTO input, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new List<string>());
        }
    }
}
