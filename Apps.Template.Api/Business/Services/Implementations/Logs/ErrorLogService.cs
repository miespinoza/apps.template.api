using Apps.Template.Api.AppDomain.Entities.Logs;
using Apps.Template.Api.Business.Services.Interfaces.Logs;
using Apps.Template.Api.Common.Logging;
using Apps.Template.Api.Repositories.Interfaces;

namespace Apps.Template.Api.Business.Services.Implementations.Logs
{
    public class ErrorLogService : IErrorLogService
    {
        /// <summary>Largo de la columna Message (ErrorLogConfiguration).</summary>
        private const int MaxMessageLength = 2000;

        private readonly IBaseRepository<ErrorLogEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public ErrorLogService(IBaseRepository<ErrorLogEntity> repository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task SaveAsync(ErrorLogRequest request, CancellationToken cancellationToken = default)
        {
            // El request que falló comparte este DbContext: sin descartar sus cambios pendientes, el
            // SaveChanges del log intentaría guardarlos de nuevo (y volvería a fallar).
            _unitOfWork.DiscardChanges();

            var errorLog = new ErrorLogEntity
            {
                TraceId = request.TraceId,
                Path = request.Path,
                Method = request.Method,
                ExceptionType = request.ExceptionType,
                Message = request.Message.Length > MaxMessageLength ? request.Message[..MaxMessageLength] : request.Message,
                StackTrace = request.StackTrace,
                RequestBody = request.RequestBody,
                UserName = request.UserName,
                CreatedAt = _timeProvider.GetLocalNow().DateTime
            };

            await _repository.AddAsync(errorLog, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
