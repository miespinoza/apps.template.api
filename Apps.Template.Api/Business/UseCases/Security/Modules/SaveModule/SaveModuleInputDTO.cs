using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Modules.SaveModule
{
    public class SaveModuleInputDTO : IInputDTO, IRequest<SaveModuleOutputDTO>
    {
        public int? Id { get; set; }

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
        public List<string> OperationCodes { get; set; } = [];

        public bool IsActive { get; set; } = true;
    }
}
