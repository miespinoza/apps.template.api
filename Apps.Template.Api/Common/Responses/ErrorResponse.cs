namespace Apps.Template.Api.Common.Responses
{
    public class ErrorResponse
    {
        public bool Success { get; set; } = false;
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = [];
        public string? TraceId { get; set; }

        public static ErrorResponse Create(
            string code,
            string message,
            List<string>? errors = null,
            string? traceId = null)
        {
            return new ErrorResponse
            {
                Code = code,
                Message = message,
                Errors = errors ?? [],
                TraceId = traceId
            };
        }
    }
}
