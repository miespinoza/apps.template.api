---
name: permisos
description: Autorización en las APIs de la plantilla base — pantallas (módulos) y operaciones, la constante en Permissions.cs, la migración SQL idempotente que siembra el catálogo (Operations, Modules, ModuleOperations) y se lo da al admin, el [HasPermission] del endpoint, el alcance por recurso (403, nunca 401) y la documentación. Usar al proteger un endpoint nuevo, al crear una pantalla o una operación, al cambiar qué permiso pide un endpoint, o al diagnosticar un 403. OBLIGATORIO antes de escribir el [HasPermission] de cualquier endpoint nuevo: consultar al usuario qué permiso lleva, verificando que exista y proponiendo reutilizar uno o crearlo (con migración que tenga rollback).
---

# Permisos

No hay roles: hay **pantallas** (módulos) y **operaciones** sobre cada pantalla. La autorización
tiene capas, y casi todo endpoint nuevo necesita al menos la primera:

| Capa | Pregunta | Dónde | Si falla |
|---|---|---|---|
| **Pantalla / operación** | ¿Tiene `MODULO` o `MODULO.OPERACION`? | `[HasPermission(...)]` en el controller | 403 |
| **Alcance por recurso** | ¿Puede actuar sobre **este** registro (este colaborador, esta organización)? | Un servicio de acceso llamado desde el caso de uso | 403 con código propio |

**Nunca 401 por falta de permiso**: el 401 es de la sesión y el front, al recibirlo, la cierra.

## Modelo

Tablas del esquema `Security`: `Modules`, `Operations`, `ModuleOperations` (el catálogo de pares
válidos), `UserModules` y `UserModuleOperations` (lo asignado a cada usuario).

- **`MODULO`** (sin operación) = **lectura**: basta con tener la pantalla asignada.
- **`MODULO.OPERACION`** = una acción concreta. Solo cuenta si la pantalla también está asignada y
  si pantalla, operación y par del catálogo están activos.
- `[HasPermission(a, b, c)]` es **OR**. `ADMIN.FULL_ACCESS` pasa siempre, sin listarlo.
- Las operaciones **no son globales**: `CREATE` en una pantalla no habilita `CREATE` en otra.

## 0. Consultar al usuario (obligatorio en todo endpoint nuevo)

**Nunca elegir el permiso de un endpoint nuevo por cuenta propia.** Antes de escribir el
`[HasPermission]`:

1. **Ubicar la pantalla** del front que consume el endpoint: su ruta, el controller del área, la
   matriz de permisos si el proyecto la tiene (`docs/matriz-permisos.md`) y `Permissions.cs`.
2. **Comprobar que el candidato existe** en los dos lugares:
   - la constante en `Security/Authorization/Permissions.cs`;
   - la migración que siembra el par (`grep -l "N'MODULO'" Migrations/*.cs` y, dentro, el
     `N'VERBO'`).

   Si la constante existe pero ninguna migración la siembra, decirlo: el permiso no funcionaría en
   una base nueva.
3. **Proponer con `AskUserQuestion`** una opción por camino posible, con la línea
   `[HasPermission(...)]` exacta en el `preview` de cada una:
   - **Reutilizar** un permiso existente: va primero, marcada `(Recommended)` cuando encaje;
   - **Operación nueva** sobre una pantalla existente (`MODULO.VERBO`);
   - **Pantalla nueva** (módulo nuevo y sus operaciones).

   En cada `description`, el porqué: qué pantalla lo consume y qué más habilita ese permiso.
4. **Esperar la respuesta** antes de escribir el atributo. Si se elige crear, seguir los pasos 1–5.

Con varios endpoints en el mismo cambio, se consultan juntos: una pregunta por endpoint, hasta 4 por
llamada.

## Decidir qué se necesita

```
¿El endpoint lo consume una pantalla que ya existe?
├─ Sí, y es solo consulta       → el permiso de lectura de esa pantalla. Sin migración.
├─ Sí, y es una acción nueva    → operación nueva sobre esa pantalla (pasos 1, 2, 3, 5)
└─ No, es una pantalla nueva    → módulo nuevo + sus operaciones (pasos 1–5)

¿El endpoint recibe el id de un registro que no todos pueden ver?  → además, paso 4.
```

Antes de inventar un verbo, reutilizar uno del catálogo: `CREATE`, `EDIT`, `DELETE`, `APPROVE`,
`REJECT`, `CANCEL`, `EXECUTE`, `DOWNLOAD` (exportar), `VIEW` (ver el detalle de otro desde una
pantalla propia), `GENERAL`, `FULL_ACCESS`.

## 1. Constante en `Security/Authorization/Permissions.cs`

Una clase anidada por pantalla, con nombre en PascalCase **inglés**. El `<summary>` lleva el nombre
de la pantalla en español y su ruta del front.

```csharp
/// <summary>Lista de clientes (configuration/customers).</summary>
public static class CustomersConfig
{
    public const string View = "CNFG_CUST";            // = código del módulo
    public const string Create = "CNFG_CUST.CREATE";
    public const string Edit = "CNFG_CUST.EDIT";
    public const string Delete = "CNFG_CUST.DELETE";
}
```

- Códigos en `UPPER_SNAKE`; las constantes llevan el nombre del verbo (`Approve`, `Download`).
- **Nunca** escribir el string a mano en un controller: siempre `Permissions.X.Y`.

## 2. Migración que siembra el catálogo

Una **migración EF nueva que solo contiene `migrationBuilder.Sql(...)`**. Nunca se edita una
migración ya aplicada, y no se usan scripts sueltos para el catálogo (skill `migraciones`).

```powershell
dotnet ef migrations add Add<Pantalla><Verbo>Permission
```

```csharp
/// <summary>
/// Agrega el par MODULO.VERBO: <qué permite y desde qué pantalla>. Se lo asigna al admin.
/// Re-ejecutable: inserta lo que falta y reactiva lo eliminado lógicamente. El Down revierte con
/// borrado lógico; volver a aplicar el Up lo reactiva.
/// </summary>
public partial class AddXxxPermission : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
SET NOCOUNT ON;
DECLARE @Now datetime2 = GETDATE();
DECLARE @SeedUser int = 0;

-- 1. Verbo (si es nuevo, o para asegurarlo).
UPDATE [Security].[Operations]
SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
WHERE [Code] = N'VERBO' AND ([IsActive] = 0 OR [IsDeleted] = 1);

IF NOT EXISTS (SELECT 1 FROM [Security].[Operations] WHERE [Code] = N'VERBO')
    INSERT INTO [Security].[Operations] ([Code], [Name], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
    VALUES (N'VERBO', N'Nombre en español', 1, @Now, @SeedUser, 0);

-- 2. Par MODULO.VERBO.
UPDATE [Security].[ModuleOperations]
SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
WHERE [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO' AND ([IsActive] = 0 OR [IsDeleted] = 1);

IF NOT EXISTS (SELECT 1 FROM [Security].[ModuleOperations] WHERE [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO')
    INSERT INTO [Security].[ModuleOperations] ([ModuleCode], [OperationCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
    VALUES (N'MODULO', N'VERBO', 1, @Now, @SeedUser, 0);

-- 3. El admin tiene todas las combinaciones del catálogo. Reactivar antes de insertar: los índices
--    únicos (UserId, ModuleCode[, OperationCode]) incluyen las filas borradas lógicamente.
DECLARE @AdminUserId int = (SELECT [Id] FROM [Security].[Users] WHERE [Username] = N'admin' AND [IsDeleted] = 0);
IF @AdminUserId IS NOT NULL
BEGIN
    UPDATE [Security].[UserModules]
    SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
    WHERE [UserId] = @AdminUserId AND [ModuleCode] = N'MODULO' AND ([IsActive] = 0 OR [IsDeleted] = 1);

    IF NOT EXISTS (SELECT 1 FROM [Security].[UserModules]
                   WHERE [UserId] = @AdminUserId AND [ModuleCode] = N'MODULO')
        INSERT INTO [Security].[UserModules] ([UserId], [ModuleCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
        VALUES (@AdminUserId, N'MODULO', 1, @Now, @SeedUser, 0);

    UPDATE [Security].[UserModuleOperations]
    SET [IsActive] = 1, [IsDeleted] = 0, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
    WHERE [UserId] = @AdminUserId AND [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO' AND ([IsActive] = 0 OR [IsDeleted] = 1);

    IF NOT EXISTS (SELECT 1 FROM [Security].[UserModuleOperations]
                   WHERE [UserId] = @AdminUserId AND [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO')
        INSERT INTO [Security].[UserModuleOperations] ([UserId], [ModuleCode], [OperationCode], [IsActive], [CreatedAt], [CreatedBy], [IsDeleted])
        VALUES (@AdminUserId, N'MODULO', N'VERBO', 1, @Now, @SeedUser, 0);
END;
");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Rollback con borrado lógico: no se pierde el historial y re-aplicar el Up lo reactiva.
        migrationBuilder.Sql(@"
SET NOCOUNT ON;
DECLARE @Now datetime2 = GETDATE();
DECLARE @SeedUser int = 0;

-- 1. Asignaciones de TODOS los usuarios al par: sin el par no conceden nada.
UPDATE [Security].[UserModuleOperations]
SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
WHERE [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO' AND [IsDeleted] = 0;

-- 2. El par del catálogo.
UPDATE [Security].[ModuleOperations]
SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
WHERE [ModuleCode] = N'MODULO' AND [OperationCode] = N'VERBO' AND [IsDeleted] = 0;

-- 3. SOLO si esta migración creó el verbo (borrar el bloque si ya existía).
IF NOT EXISTS (SELECT 1 FROM [Security].[ModuleOperations] WHERE [OperationCode] = N'VERBO' AND [IsDeleted] = 0)
    UPDATE [Security].[Operations]
    SET [IsActive] = 0, [IsDeleted] = 1, [UpdatedAt] = @Now, [UpdatedBy] = @SeedUser
    WHERE [Code] = N'VERBO' AND [IsDeleted] = 0;
");
    }
}
```

**Pantalla nueva:** antes del paso 2, insertar el módulo en `[Security].[Modules]` con el mismo
patrón (UPDATE que reactiva + `IF NOT EXISTS` INSERT), **padres antes que hijos** por la FK de
`ParentCode`. En el `Down`, desactivar todo lo del módulo de hijos a padres: `UserModuleOperations`,
`UserModules`, `ModuleOperations` y por último `Modules`.

**Reglas del `Down`:** revierte exactamente lo que creó el `Up`, en orden inverso; siempre con
borrado lógico (`IsActive = 0, IsDeleted = 1`), nunca `DELETE`; se puede correr dos veces sin error;
y lo que la migración no creó no se toca. Probarlo con `dotnet ef database update <Anterior>` y
luego `dotnet ef database update`.

Nunca hacen falta datos de prueba en la migración: solo el admin recibe el permiso.

## 3. `[HasPermission]` en el endpoint

```csharp
[HasPermission(Permissions.CustomersConfig.Create)]
[HttpPost]
public async Task<ActionResult<BaseResponse<XOutputDTO>>> Create(...)
```

- **Listar todas las pantallas que consumen el endpoint** (OR). Un GET que usan tres pantallas
  lleva las tres.
- Si el mismo endpoint guarda altas y ediciones, pide `Create` **o** `Edit`.
- Autoservicio que usa cualquier usuario (perfil, cambio de contraseña): el permiso general por
  defecto del proyecto.
- Herramientas de soporte sin pantalla: `Permissions.Admin.FullAccess`.
- No agregar `Admin.FullAccess` junto a otro permiso: ya pasa siempre.

## 4. Alcance por recurso

`[HasPermission]` solo dice "puede usar la pantalla". Si el endpoint recibe el id de un registro que
no todos pueden ver (otro colaborador, otra organización, el documento de otro), el caso de uso lo
comprueba con un **servicio de acceso**:

```csharp
public interface IXAccessService
{
    /// <summary>Lanza ForbiddenException (403 X_ACCESS_DENIED) si el usuario no puede actuar sobre el registro.</summary>
    Task EnsureCanAccessAsync(int id, CancellationToken cancellationToken = default);
}
```

- Lanza `ForbiddenException(ErrorCodes.XAccessDenied, "...")` → 403 con un código propio
  (`EMPLOYEE_ACCESS_DENIED`, `ORGANIZATION_ACCESS_DENIED`). Si el proyecto no tiene
  `ForbiddenException`, ver la skill `arquitectura` ("Errores y códigos HTTP").
- **Dónde llamarlo:** en el Validator cuando el caso de uso solo se invoca por su endpoint. **Al
  inicio del InputPort** cuando ese InputPort también lo reutiliza otro caso de uso que no pasa por
  su Validator (por ejemplo, una exportación a Excel que reutiliza el InputPort del reporte): el
  control tiene que viajar con él.
- En listados, el alcance es un **filtro en la consulta** (solo lo que el usuario puede ver), no un
  403.
- Los permisos que dan alcance global (por ejemplo, la pantalla de administración) se pasan como
  parámetro y se documentan en el `<summary>`.

## 5. Documentación (en el mismo cambio)

| Documento | Qué agregar |
|---|---|
| Matriz de permisos (`docs/matriz-permisos.md`, si existe) | La fila `\| Verbo \| Endpoint \| Por qué va aquí \|` en la sección de la pantalla. Marcar **+ alcance** si aplica el paso 4 |
| Contrato del front | Qué permiso exige la pantalla o la acción, y los códigos 403 nuevos (skill `contrato-api`) |
| `CHANGELOG.md` | `[Unreleased]` → `### Agregado` (el permiso) y `### Base de datos` (la migración) |

## Trampas conocidas

- **"La operación no pertenece al módulo indicado"** al asignar un permiso: falta el par en
  `ModuleOperations`, es decir, falta la migración del paso 2. No es un bug de la asignación.
- **La operación se asigna después de la pantalla**: al revés falla porque el usuario aún no tiene
  el módulo.
- **Probar con el admin no prueba nada**: `ADMIN.FULL_ACCESS` pasa siempre. El 403 se verifica con
  un usuario que tenga solo la pantalla, o solo la operación vecina.
- **Una operación sin su pantalla no concede nada**, aunque sus filas sigan activas.
- **El string viaja tal cual al front** (`MODULO.OPERACION`, con punto): no inventar otro formato en
  los documentos.
