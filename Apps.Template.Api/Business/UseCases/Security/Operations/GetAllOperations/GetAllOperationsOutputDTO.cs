using Apps.Template.Api.Business.Contracts;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations
{
    public class GetAllOperationsOutputDTO : IOutputDTO
    {
        public List<GetOperationOutputDTO> Items { get; set; } = [];
    }

    public class GetOperationOutputDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
