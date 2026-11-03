namespace Apps.Template.Api.Security.Permissions
{
    public interface IPermissionService
    {
        /// <summary>
        /// <c>true</c> si el usuario activo tiene alguno de los permisos (OR). <c>ADMIN.FULL_ACCESS</c> y
        /// los usuarios desarrolladores pasan siempre.
        /// </summary>
        Task<bool> HasAnyPermissionAsync(int userId, IReadOnlyCollection<string> permissions,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Permisos efectivos del usuario: <c>MODULO</c> por cada pantalla asignada y activa, y
        /// <c>MODULO.OPERACION</c> por cada operación asignada cuya pantalla, operación y par del
        /// catálogo siguen activos.
        /// </summary>
        Task<HashSet<string>> GetGrantedPermissionsAsync(int userId, CancellationToken cancellationToken = default);
    }
}
