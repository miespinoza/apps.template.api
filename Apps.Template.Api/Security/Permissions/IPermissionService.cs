namespace Apps.Template.Api.Security.Permissions
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(int userId, string permission,
            CancellationToken cancellationToken = default);
    }
}
