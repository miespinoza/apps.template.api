using Apps.Template.Api.AppDomain.Base;

namespace Apps.Template.Api.AppDomain.Entities.Logs
{
    public class ErrorLogEntity : BaseEntity
    {
        public string TraceId { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string ExceptionType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? RequestBody { get; set; }
        public string? UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
