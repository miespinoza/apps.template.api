namespace Apps.Template.Api.Business.Rules.Security
{
    /// <summary>
    /// Mensajes de cara al usuario que repiten varios casos de uso de seguridad. Un solo lugar, para
    /// que el texto (y el contrato documentado para el front) no diverja.
    /// </summary>
    public static class SecurityMessages
    {
        public const string UserRequired = "El usuario es requerido.";
        public const string UserNotFound = "El usuario indicado no existe o está inactivo.";
        public const string ModuleCodeRequired = "El código del módulo es requerido.";
        public const string ModuleNotFound = "El módulo indicado no existe.";
        public const string OperationCodeRequired = "El código de la operación es requerido.";
        public const string OperationNotFound = "La operación indicada no existe.";

        public static string CodeTooLong(string field, int max) => $"El {field} no puede tener más de {max} caracteres.";
    }
}
