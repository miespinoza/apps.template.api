namespace Apps.Template.Api.Business.Contracts
{
    public interface IInputPort<TInputDTO, TOutputDTO>
        where TInputDTO : IRequest<TOutputDTO>
        where TOutputDTO : IOutputDTO
    {
        Task<TOutputDTO> ExecuteAsync(
            TInputDTO input,
            CancellationToken cancellationToken = default);
    }
}
