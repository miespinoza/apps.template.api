namespace Apps.Template.Api.Common.Responses
{
    public class BaseResponse<T>
    {
        public bool Success { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public T? Response { get; set; }
        public ErrorResponse? Error { get; set; }

        public static BaseResponse<T> Ok(T data, string message = "Operación realizada correctamente.")
        {
            return new BaseResponse<T>
            {
                Success = true,
                Code = "OK",
                Message = message,
                Response = data
            };
        }

        public static BaseResponse<T> Fail(ErrorResponse error)
        {
            return new BaseResponse<T>
            {
                Success = false,
                Code = error.Code,
                Message = error.Message,
                Error = error
            };
        }
    }
}
