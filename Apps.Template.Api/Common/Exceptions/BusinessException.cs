namespace Apps.Template.Api.Common.Exceptions
{
    public class BusinessException : Exception
    {
        public string Code { get; } = string.Empty;
        public BusinessException(string code, string message) : base(message) => Code = code;
    }
}
