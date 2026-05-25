using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.GetAllOperations
{
    public interface IGetAllOperationsInputPort : IInputPort<EmptyInputDTO<GetAllOperationsOutputDTO>, GetAllOperationsOutputDTO>
    {

    }
    public class GetAllOperationsInputPort : IGetAllOperationsInputPort
    {
        private readonly IOperationService _operationService;

        public GetAllOperationsInputPort(IOperationService operationService)
        {
            _operationService = operationService;
        }

        public async Task<GetAllOperationsOutputDTO> ExecuteAsync(EmptyInputDTO<GetAllOperationsOutputDTO> input, CancellationToken cancellationToken = default)
        {
            var operations = await _operationService.GetAllAsync(cancellationToken);

            return new GetAllOperationsOutputDTO()
            {
                Items = operations.Select(x => new GetOperationOutputDTO
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    IsActive = x.IsActive
                }).ToList()
            };
        }
    }
}
