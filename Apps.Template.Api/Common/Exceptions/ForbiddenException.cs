namespace Apps.Template.Api.Common.Exceptions
{
    /// <summary>
    /// El usuario tiene sesión y permiso de pantalla, pero no puede actuar sobre ESTE recurso
    /// (alcance por recurso). Se traduce a 403 con un código propio, nunca a 401: ante un 401 el
    /// front cierra la sesión.
    /// </summary>
    public class ForbiddenException : Exception
    {
        public string Code { get; }

        public ForbiddenException(string code, string message) : base(message) => Code = code;
    }
}
