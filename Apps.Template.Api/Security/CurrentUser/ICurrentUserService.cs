namespace Apps.Template.Api.Security.CurrentUser
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        int? EmployeeId { get; }
        string? Username { get; }
        bool IsDeveloper { get; }
        bool IsAuthenticated { get; }
    }
}
