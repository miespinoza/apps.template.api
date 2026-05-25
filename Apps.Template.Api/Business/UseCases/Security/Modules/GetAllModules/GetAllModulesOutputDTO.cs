using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.GetAllModules
{
    public class GetAllModulesOutputDTO : IOutputDTO
    {
        public List<GetModuleOutputDTO> Items { get; set; } = [];
    }

    public class GetModuleOutputDTO : IOutputDTO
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

        public List<GetOperationOutputDTO> OperationCodes { get; set; } = [];

        public int Order { get; set; }
        public bool IsActive { get; set; }
    }
}
