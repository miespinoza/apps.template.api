using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public class AssignOperationToUserOutputDTO : IOutputDTO
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string OperationCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
