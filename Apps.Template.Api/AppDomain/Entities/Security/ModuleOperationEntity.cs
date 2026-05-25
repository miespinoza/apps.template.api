using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class ModuleOperationEntity : AuditableEntity
    {
        public string ModuleCode { get; set; } = string.Empty;
        public string OperationCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public ModuleEntity Module { get; set; } = null!;
        public OperationEntity Operation { get; set; } = null!;
    }
}
