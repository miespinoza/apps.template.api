namespace Apps.Template.Api.Business.Contracts
{
    public class ByCodeInputDTO<TOutput> : IInputDTO, IRequest<TOutput>
        where TOutput : IOutputDTO
    {
        public string Code { get; set; } = string.Empty;
    }
}
