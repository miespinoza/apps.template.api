namespace Apps.Template.Api.Business.Contracts
{
    public interface IRequestValidator<TInputDTO, TOutputDTO>
        where TInputDTO : IRequest<TOutputDTO>
        where TOutputDTO : IOutputDTO
    {
        Task<List<string>> ValidateAsync(
            TInputDTO input,
            CancellationToken cancellationToken = default);
    }
}
