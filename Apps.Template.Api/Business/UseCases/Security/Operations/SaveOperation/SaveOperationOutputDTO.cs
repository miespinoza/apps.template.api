using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.SaveOperation
{
    public class SaveOperationOutputDTO : IOutputDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
