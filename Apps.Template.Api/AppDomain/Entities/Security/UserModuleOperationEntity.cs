using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class UserModuleOperationEntity : AuditableEntity
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string OperationCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public UserEntity User { get; set; } = null!;
        public UserModuleEntity UserModule { get; set; } = null!;
        public ModuleOperationEntity ModuleOperation { get; set; } = null!;
    }
}
