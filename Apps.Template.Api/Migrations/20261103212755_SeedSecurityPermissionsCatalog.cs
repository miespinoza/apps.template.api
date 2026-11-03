using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apps.Template.Api.Migrations
{
    /// <summary>
    /// Siembra el catálogo de permisos de la plantilla (Security/Authorization/Permissions.cs): las
    /// pantallas USERS, MODULES, OPERATIONS, USER_PERMISSIONS y EMPLOYEES, las operaciones CREATE y EDIT,
    /// sus pares en ModuleOperations, y se lo asigna todo al usuario admin.
    /// Re-ejecutable: inserta lo que falta y reactiva lo eliminado lógicamente (sin chocar con los índices
    /// únicos). El Down revierte con borrado lógico; volver a aplicar el Up lo reactiva.
    /// </summary>
    public partial class SeedSecurityPermissionsCatalog : Migration
    {
        // Catálogo que crea esta migración. Up y Down lo declaran igual para revertir exactamente lo mismo.
        private const string CatalogSql = @"
DECLARE @Modules TABLE ([Code] nvarchar(100) PRIMARY KEY, [Name] nvarchar(200), [Subtitle] nvarchar(300),
    [Description] nvarchar(1000), [Icon] nvarchar(200), [Url] nvarchar(500), [Order] int);
INSERT INTO @Modules VALUES
    (N'USERS',            N'Usuarios',              N'Seguridad', N'Alta y edición de usuarios.',                        N'users',     N'/security/users',            10),
    (N'MODULES',          N'Módulos',               N'Seguridad', N'Pantallas del sistema y sus operaciones.',           N'grid',      N'/security/modules',          20),
    (N'OPERATIONS',       N'Operaciones',           N'Seguridad', N'Catálogo de operaciones.',                           N'list',      N'/security/operations',       30),
    (N'USER_PERMISSIONS', N'Permisos de usuario',   N'Seguridad', N'Asignar y quitar pantallas y operaciones a usuarios.', N'key',     N'/security/user-permissions', 40),
    (N'EMPLOYEES',        N'Colaboradores',         N'RRHH',      N'Alta y edición de colaboradores.',                   N'id-card',   N'/rh/employees',              50);

DECLARE @Operations TABLE ([Code] nvarchar(100) PRIMARY KEY, [Name] nvarchar(200));
INSERT INTO @Operations VALUES
    (N'CREATE', N'Crear'),
    (N'EDIT',   N'Editar');

-- Pares MODULO.OPERACION: todas las pantallas con todas las operaciones.
DECLARE @Pairs TABLE ([ModuleCode] nvarchar(100), [OperationCode] nvarchar(100), PRIMARY KEY ([ModuleCode], [OperationCode]));
INSERT INTO @Pairs SELECT m.[Code], o.[Code] FROM @Modules m CROSS JOIN @Operations o;
";

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET NOCOUNT ON;
DECLARE @Now datetime2 = GETDATE();
DECLARE @SeedUser int = 0;
" + CatalogSql + @"
-- 1. Pantallas.
UPDATE m SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[Modules] m JOIN @Modules s ON s.[Code] = m.[Code]
WHERE m.[IsActive] = 0 OR m.[IsDeleted] = 1;

INSERT INTO [Security].[Modules] ([Code], [ParentCode], [Name], [Title], [Subtitle], [Description], [Icon], [Type], [Url], [Order], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
SELECT s.[Code], NULL, s.[Name], s.[Name], s.[Subtitle], s.[Description], s.[Icon], N'MENU', s.[Url], s.[Order], 1, @Now, @SeedUser, 0
FROM @Modules s
WHERE NOT EXISTS (SELECT 1 FROM [Security].[Modules] m WHERE m.[Code] = s.[Code]);

-- 2. Operaciones.
UPDATE o SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[Operations] o JOIN @Operations s ON s.[Code] = o.[Code]
WHERE o.[IsActive] = 0 OR o.[IsDeleted] = 1;

INSERT INTO [Security].[Operations] ([Code], [Name], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
SELECT s.[Code], s.[Name], 1, @Now, @SeedUser, 0
FROM @Operations s
WHERE NOT EXISTS (SELECT 1 FROM [Security].[Operations] o WHERE o.[Code] = s.[Code]);

-- 3. Pares del catálogo.
UPDATE mo SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[ModuleOperations] mo JOIN @Pairs p ON p.[ModuleCode] = mo.[ModuleCode] AND p.[OperationCode] = mo.[OperationCode]
WHERE mo.[IsActive] = 0 OR mo.[IsDeleted] = 1;

INSERT INTO [Security].[ModuleOperations] ([ModuleCode], [OperationCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
SELECT p.[ModuleCode], p.[OperationCode], 1, @Now, @SeedUser, 0
FROM @Pairs p
WHERE NOT EXISTS (SELECT 1 FROM [Security].[ModuleOperations] mo
                  WHERE mo.[ModuleCode] = p.[ModuleCode] AND mo.[OperationCode] = p.[OperationCode]);

-- 4. El admin tiene todas las combinaciones del catálogo. Se reactiva lo borrado en lugar de insertarlo
--    de nuevo: los índices únicos de UserModules y UserModuleOperations incluyen las filas borradas.
DECLARE @AdminUserId int = (SELECT [Id] FROM [Security].[Users] WHERE [Username] = N'admin' AND [IsDeleted] = 0);
IF @AdminUserId IS NOT NULL
BEGIN
    UPDATE um SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
    FROM [Security].[UserModules] um JOIN @Modules s ON s.[Code] = um.[ModuleCode]
    WHERE um.[UserId] = @AdminUserId AND (um.[IsActive] = 0 OR um.[IsDeleted] = 1);

    INSERT INTO [Security].[UserModules] ([UserId], [ModuleCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
    SELECT @AdminUserId, s.[Code], 1, @Now, @SeedUser, 0
    FROM @Modules s
    WHERE NOT EXISTS (SELECT 1 FROM [Security].[UserModules] um WHERE um.[UserId] = @AdminUserId AND um.[ModuleCode] = s.[Code]);

    UPDATE umo SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
    FROM [Security].[UserModuleOperations] umo
    JOIN @Pairs p ON p.[ModuleCode] = umo.[ModuleCode] AND p.[OperationCode] = umo.[OperationCode]
    WHERE umo.[UserId] = @AdminUserId AND (umo.[IsActive] = 0 OR umo.[IsDeleted] = 1);

    INSERT INTO [Security].[UserModuleOperations] ([UserId], [ModuleCode], [OperationCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
    SELECT @AdminUserId, p.[ModuleCode], p.[OperationCode], 1, @Now, @SeedUser, 0
    FROM @Pairs p
    WHERE NOT EXISTS (SELECT 1 FROM [Security].[UserModuleOperations] umo
                      WHERE umo.[UserId] = @AdminUserId AND umo.[ModuleCode] = p.[ModuleCode] AND umo.[OperationCode] = p.[OperationCode]);
END;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback con borrado lógico, de hijos a padres: no se pierde el historial y re-aplicar el Up
            // lo reactiva. Se puede correr dos veces: solo toca filas con IsDeleted = 0.
            migrationBuilder.Sql(@"
SET NOCOUNT ON;
DECLARE @Now datetime2 = GETDATE();
DECLARE @SeedUser int = 0;
" + CatalogSql + @"
-- 1. Operaciones asignadas a CUALQUIER usuario sobre estas pantallas.
UPDATE umo SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[UserModuleOperations] umo JOIN @Modules s ON s.[Code] = umo.[ModuleCode]
WHERE umo.[IsDeleted] = 0;

-- 2. Pantallas asignadas a cualquier usuario.
UPDATE um SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[UserModules] um JOIN @Modules s ON s.[Code] = um.[ModuleCode]
WHERE um.[IsDeleted] = 0;

-- 3. Pares del catálogo de estas pantallas.
UPDATE mo SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[ModuleOperations] mo JOIN @Modules s ON s.[Code] = mo.[ModuleCode]
WHERE mo.[IsDeleted] = 0;

-- 4. Las pantallas.
UPDATE m SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[Modules] m JOIN @Modules s ON s.[Code] = m.[Code]
WHERE m.[IsDeleted] = 0;

-- 5. Las operaciones las creó esta migración, pero otra pantalla pudo empezar a usarlas después:
--    solo se dan de baja si ningún par activo las ocupa.
UPDATE o SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
FROM [Security].[Operations] o JOIN @Operations s ON s.[Code] = o.[Code]
WHERE o.[IsDeleted] = 0
  AND NOT EXISTS (SELECT 1 FROM [Security].[ModuleOperations] mo WHERE mo.[OperationCode] = o.[Code] AND mo.[IsDeleted] = 0);
");
        }
    }
}
