using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.AssignModuleToUser
{
    public class AssignModuleToUserInputDTO : IInputDTO, IRequest<AssignModuleToUserOutputDTO>
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public bool Remove { get; set; }
    }
}
