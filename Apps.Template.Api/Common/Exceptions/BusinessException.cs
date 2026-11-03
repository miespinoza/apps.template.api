namespace Apps.Template.Api.Common.Exceptions
{
    /// <summary>
    /// Regla de negocio que no se pudo comprobar antes de ejecutar (400). El mensaje lo ve el usuario
    /// final: en español, frase completa, qué está mal y cómo corregirlo.
    /// </summary>
    public class BusinessException : Exception
    {
        public string Code { get; }

        public BusinessException(string code, string message) : base(message) => Code = code;
    }
}
