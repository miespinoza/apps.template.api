using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public class SaveModuleOutputDTO : IOutputDTO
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

        public string Message { get; set; } = string.Empty;
        public List<string> InvalidOperationCodes { get; set; } = new();
    }
}
