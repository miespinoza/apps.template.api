using Apps.Template.Api.AppDomain.Entities.Logs;
using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Common.Logging;
using Apps.Template.Api.Repositories.Interfaces;

namespace Apps.Template.Api.Business.Services.Implementations.Logs
{
    public class ErrorLogService : IErrorLogService
    {
        private readonly IBaseRepository<ErrorLogEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ErrorLogService(
            IBaseRepository<ErrorLogEntity> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task SaveAsync(ErrorLogRequest request, CancellationToken cancellationToken = default)
        {
            var errorLog = new ErrorLogEntity
            {
                TraceId = request.TraceId,
                Path = request.Path,
                Method = request.Method,
                ExceptionType = request.ExceptionType,
                Message = request.Message,
                StackTrace = request.StackTrace,
                RequestBody = request.RequestBody,
                UserName = request.UserName,
                CreatedAt = DateTime.UtcNow,
            };

            await _repository.AddAsync(errorLog, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
