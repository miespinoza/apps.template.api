using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class OperationEntity : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public ICollection<ModuleOperationEntity> ModuleOperations { get; set; } = [];
    }
}
