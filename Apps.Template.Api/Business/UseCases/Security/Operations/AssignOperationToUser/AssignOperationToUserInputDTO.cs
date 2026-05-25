using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public class AssignOperationToUserInputDTO : IInputDTO, IRequest<AssignOperationToUserOutputDTO>
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string OperationCode { get; set; } = string.Empty;
        public bool Remove { get; set; }
    }
}
