namespace Apps.Template.Api.Business.Services.Interfaces.Security
{
    public interface IUserService
    {
        Task<bool> ExistsByIdAsync(int userId,
            CancellationToken cancellationToken = default);
    }
}
