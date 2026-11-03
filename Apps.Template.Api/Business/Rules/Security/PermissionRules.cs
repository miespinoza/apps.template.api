using Apps.Template.Api.Security.Authorization;

namespace Apps.Template.Api.Business.Rules.Security
{
    /// <summary>
    /// Decide si un conjunto de permisos efectivos concede alguno de los requeridos. Pura y sin base de
    /// datos: quien la llama ya resolvió qué pantallas y operaciones están activas para el usuario.
    /// </summary>
    public static class PermissionRules
    {
        /// <summary>
        /// <c>true</c> si <paramref name="granted"/> tiene <c>ADMIN.FULL_ACCESS</c> o alguno de los
        /// <paramref name="required"/> (OR). La comparación no distingue mayúsculas.
        /// </summary>
        public static bool IsGranted(IReadOnlySet<string> granted, IEnumerable<string> required)
            => HasFullAccess(granted) || required.Any(granted.Contains);

        /// <summary><c>true</c> si tiene <c>ADMIN.FULL_ACCESS</c>: pasa cualquier permiso.</summary>
        public static bool HasFullAccess(IReadOnlySet<string> granted) => granted.Contains(Permissions.Admin.FullAccess);

        /// <summary>Arma el permiso <c>MODULO.OPERACION</c> tal como viaja al front.</summary>
        public static string Compose(string moduleCode, string operationCode) => $"{moduleCode}.{operationCode}";

        /// <summary>Normaliza un código de pantalla u operación: sin espacios y en mayúsculas.</summary>
        public static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

        /// <summary>Códigos normalizados, sin vacíos ni repetidos, en el orden en que llegaron.</summary>
        public static List<string> NormalizeCodes(IEnumerable<string?>? codes)
            => (codes ?? [])
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(NormalizeCode)
                .Distinct()
                .ToList();
    }
}
