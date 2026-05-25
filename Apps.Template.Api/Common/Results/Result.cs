using Apps.Template.Api.Common.Errors;

namespace Apps.Template.Api.Common.Results
{
    public class Result<T>
    {
        public bool IsSucess { get; }
        public bool IsFailure { get; }
        public T? Value { get; }
        public Error? Error { get; set; }

        private Result(T value) 
        {
            IsSucess = true;
            Value = value;
        }

        private Result(Error error)
        {
            IsSucess = false;
            Error = error;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value);
        }

        public static Result<T> Failure(string code, string message)
        {
            return new Result<T>(new Error(code, message));
        }

        public static Result<T> Failure(Error error)
        {
            return new Result<T>(error);
        }
    }
}
