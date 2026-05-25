namespace Apps.Template.Api.Common.Logging
{
    public class ErrorLogRequest
    {
        public string TraceId { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string ExceptionType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string? RequestBody { get; set; }
        public string? UserName { get; set; }
    }
}
