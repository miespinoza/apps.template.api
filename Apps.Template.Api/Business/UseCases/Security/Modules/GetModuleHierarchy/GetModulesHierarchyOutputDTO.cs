using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetModuleHierarchy
{
    public class GetModulesHierarchyOutputDTO : IOutputDTO
    {
        public List<GetModuleHierarchyItemOutputDTO> Modules { get; set; } = [];
    }

    public class GetModuleHierarchyItemOutputDTO : IOutputDTO
    {
        public int Id { get; set; }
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
        public List<GetModuleHierarchyItemOutputDTO> Children { get; set; } = [];
        public List<OperationItemsDTO> Operations { get; set; } = [];
    }

    public class OperationItemsDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Permissions { get; set; } = string.Empty; // concatenacion de Module.Code + . + Operation code => ADMIN.FULL_ACCESS
    }
}
