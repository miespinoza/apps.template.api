namespace Apps.Template.Api.Business.Contracts
{
    public class ByIdInputDTO<TOutput> : IInputDTO, IRequest<TOutput>
        where TOutput : IOutputDTO
    {
        public int Id { get; set; }
    }
}
