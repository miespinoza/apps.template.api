using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class UserModuleEntity : AuditableEntity
    {
        public int UserId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public UserEntity User { get; set; } = null!;
        public ModuleEntity Module { get; set; } = null!;

        public ICollection<UserModuleOperationEntity> UserModuleOperations { get; set; } = [];
    }
}
