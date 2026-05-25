using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Security
{
    public class ModuleEntity : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;
        public string? ParentCode { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsActive { get; set; }

        public ModuleEntity? Parent {  get; set; }
        public ICollection<ModuleEntity> Children { get; set; } = [];

        public ICollection<ModuleOperationEntity> ModuleOperations { get; set; } = [];
    }
}
