namespace Apps.Template.Api.Business.Contracts
{
    public class EmptyInputDTO<TOutput> : IInputDTO, IRequest<TOutput>
        where TOutput : IOutputDTO
    {
    }
}
