namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IModuleOperationService
    {
        /// <summary>El par MODULO.OPERACION existe en el catálogo y está activo.</summary>
        Task<bool> ExistsActiveAsync(string moduleCode, string operationCode, CancellationToken cancellationToken = default);
    }
}
