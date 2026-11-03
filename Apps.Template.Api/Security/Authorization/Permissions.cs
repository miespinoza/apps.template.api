namespace Apps.Template.Api.Security.Authorization
{
    /// <summary>
    /// Catálogo de permisos: <c>MODULO</c> (lectura: tener la pantalla) o <c>MODULO.OPERACION</c>.
    /// Cada constante tiene que existir también en la base: la siembra una migración SQL idempotente
    /// (skill permisos). Nunca escribir el string a mano en un controller.
    /// </summary>
    public static class Permissions
    {
        /// <summary>Administración total. Pasa siempre, sin listarlo en los endpoints.</summary>
        public static class Admin
        {
            public const string View = "ADMIN";
            public const string FullAccess = "ADMIN.FULL_ACCESS";
        }

        /// <summary>Usuarios (security/users).</summary>
        public static class Users
        {
            public const string View = "USERS";
            public const string Create = "USERS.CREATE";
            public const string Edit = "USERS.EDIT";
        }

        /// <summary>Pantallas del sistema (security/modules).</summary>
        public static class Modules
        {
            public const string View = "MODULES";
            public const string Create = "MODULES.CREATE";
            public const string Edit = "MODULES.EDIT";
        }

        /// <summary>Operaciones del catálogo (security/operations).</summary>
        public static class Operations
        {
            public const string View = "OPERATIONS";
            public const string Create = "OPERATIONS.CREATE";
            public const string Edit = "OPERATIONS.EDIT";
        }

        /// <summary>Permisos de usuario: asignar y quitar pantallas y operaciones (security/user-permissions).</summary>
        public static class UserPermissions
        {
            public const string View = "USER_PERMISSIONS";
            public const string Edit = "USER_PERMISSIONS.EDIT";
        }

        /// <summary>Colaboradores (rh/employees). Área de ejemplo de la plantilla.</summary>
        public static class Employees
        {
            public const string View = "EMPLOYEES";
            public const string Create = "EMPLOYEES.CREATE";
            public const string Edit = "EMPLOYEES.EDIT";
        }
    }
}
