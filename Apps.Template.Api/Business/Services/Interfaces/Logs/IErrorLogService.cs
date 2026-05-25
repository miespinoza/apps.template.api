using Apps.Template.Api.Common.Logging;

namespace Apps.Template.Api.Business.Services.Interfaces.Logs
{
    public interface IErrorLogService
    {
        Task SaveAsync(ErrorLogRequest request, CancellationToken cancellationToken = default);
    }
}
