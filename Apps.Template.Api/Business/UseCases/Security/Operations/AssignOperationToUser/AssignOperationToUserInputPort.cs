using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Business.Contracts;
using Apps.Template.Api.Business.Rules.Security;
using Apps.Template.Api.Business.Services.Interfaces.Security;

namespace Apps.Template.Api.Business.UseCases.Security.Operations.AssignOperationToUser
{
    public interface IAssignOperationToUserInputPort : IInputPort<AssignOperationToUserInputDTO, AssignOperationToUserOutputDTO>
    {
    }

    /// <summary>Asigna (o quita, con <c>Remove</c>) una operación de una pantalla a un usuario.</summary>
    public class AssignOperationToUserInputPort : IAssignOperationToUserInputPort
    {
        private readonly IUserPermissionService _userPermissionService;

        public AssignOperationToUserInputPort(IUserPermissionService userPermissionService)
        {
            _userPermissionService = userPermissionService;
        }

        public async Task<AssignOperationToUserOutputDTO> ExecuteAsync(AssignOperationToUserInputDTO input, CancellationToken cancellationToken = default)
        {
            var moduleCode = PermissionRules.NormalizeCode(input.ModuleCode);
            var operationCode = PermissionRules.NormalizeCode(input.OperationCode);

            // Incluye la fila borrada: se reactiva en lugar de insertar otra (índice único UserId + ModuleCode + OperationCode).
            var assignment = await _userPermissionService.GetUserModuleOperationIncludingDeletedAsync(
                    input.UserId, moduleCode, operationCode, cancellationToken)
                ?? new UserModuleOperationEntity { UserId = input.UserId, ModuleCode = moduleCode, OperationCode = operationCode };

            assignment.IsActive = !input.Remove;
            assignment.IsDeleted = input.Remove;

            await _userPermissionService.SaveUserModuleOperationAsync(assignment, cancellationToken);

            return new AssignOperationToUserOutputDTO
            {
                UserId = assignment.UserId,
                ModuleCode = assignment.ModuleCode,
                OperationCode = assignment.OperationCode,
                IsActive = assignment.IsActive,
                Message = input.Remove
                    ? "Operación quitada al usuario correctamente."
                    : "Operación asignada al usuario correctamente."
            };
        }
    }
}
