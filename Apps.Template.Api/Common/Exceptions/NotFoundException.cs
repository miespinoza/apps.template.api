using Apps.Template.Api.Common.Errors;

namespace Apps.Template.Api.Common.Exceptions
{
    public class NotFoundException : Exception
    {
        public string Code { get; }

        public NotFoundException(string message) : this(ErrorCodes.NotFound, message) { }

        public NotFoundException(string code, string message) : base(message) => Code = code;
    }
}
