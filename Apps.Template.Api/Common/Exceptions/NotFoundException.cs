using Apps.Template.Api.Common.Errors;

namespace Apps.Template.Api.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public string Code { get; } = string.Empty;

        public NotFoundException(string message) : base(message) => Code = ErrorCodes.NotFound;
    }
}
