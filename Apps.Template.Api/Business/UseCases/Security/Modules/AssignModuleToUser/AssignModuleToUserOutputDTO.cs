using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public class AssignModuleToUserOutputDTO : IOutputDTO
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
