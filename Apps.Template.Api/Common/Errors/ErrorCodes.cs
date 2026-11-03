namespace Apps.Template.Api.Common.Errors
{
    /// <summary>
    /// Códigos de error del contrato HTTP. El front decide por el código, nunca por el texto, así que
    /// un código publicado no se renombra (sería un cambio que rompe, skill contrato-api).
    /// </summary>
    public static class ErrorCodes
    {
        // Generales
        public const string ValidationError = "VALIDATION_ERROR";
        public const string NotFound = "NOT_FOUND";
        public const string BusinessError = "BUSINESS_ERROR";
        public const string InternalError = "INTERNAL_ERROR";

        // Sesión y autorización
        /// <summary>401: sin sesión, token vencido o inválido. El front cierra la sesión.</summary>
        public const string Unauthorized = "UNAUTHORIZED";
        /// <summary>403: la sesión es válida pero no tiene el permiso de la pantalla u operación.</summary>
        public const string Forbidden = "FORBIDDEN";

        // Autenticación
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
    }
}
