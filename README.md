# Apps.Template.Api: plantilla base de APIs .NET

Plantilla de `dotnet new` para APIs ASP.NET Core (.NET 10, EF Core, SQL Server) con Clean Architecture
por convención de carpetas y vertical slice sobre Interactor / Validator / InputPort. Trae seguridad
por pantallas y operaciones, manejo uniforme de errores, auditoría, pruebas y los estándares para
trabajar con Claude Code.

## Crear un proyecto

```powershell
dotnet new install <ruta de esta carpeta>
dotnet new clean-api -n Apps.MiSistema.Api
```

`Apps.Template.Api` se reemplaza por el nombre nuevo en carpetas, namespaces, la solución y el
proyecto de tests. El `UserSecretsId` se regenera solo.

Después:

1. Completar `CLAUDE.md`: nombre, descripción y "Particularidades de este proyecto".
2. Revisar el workflow (`.github/workflows/build-test.yml`): ajustar las ramas si no son `DEV` y `main`.
3. Reemplazar o borrar el área de ejemplo `RRHH/Employee` (entidad, servicio, caso de uso, controller,
   tests y el permiso `EMPLOYEES`).
4. Poner la versión del contrato en `<Version>` del `.csproj` y empezar el `CHANGELOG.md`.

## Configuración

`appsettings.json` no lleva secretos. En desarrollo se usan user-secrets:

```powershell
cd Apps.Template.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<cadena de conexión>"
dotnet user-secrets set "JwtSettings:SecretKey" "<clave aleatoria de al menos 32 bytes>"
```

En los servidores, con variables de entorno: `ConnectionStrings__DefaultConnection` y
`JwtSettings__SecretKey`. La API no arranca si la clave falta o es corta.

Para generar una clave: `[Convert]::ToBase64String((1..48 | % { Get-Random -Max 256 }) -as [byte[]])`.

Otros valores: `JwtSettings:ExpirationMinutes` (1–1440) y `Cors:AllowedOrigins` (orígenes del front).

## Base de datos

```powershell
dotnet ef database update --project Apps.Template.Api
```

Las migraciones crean el esquema, el usuario `admin` con `ADMIN.FULL_ACCESS` y el catálogo de
permisos de la plantilla. La contraseña inicial del admin es conocida por el equipo: **cámbiala en
cada ambiente** (actualizando `Security.Users.Credential` con un hash BCrypt nuevo) antes de exponerlo.

## Correr y probar

```powershell
dotnet run --project Apps.Template.Api      # documentación en /scalar (solo Development)
dotnet test
```

`Apps.Template.Api/Apps.Template.Api.http` tiene ejemplos de requests.

## Qué trae

| Pieza | Dónde |
|---|---|
| Caso de uso Interactor → Validator → InputPort | `Business/UseCases/<Área>/<Nombre>/` |
| Reglas puras y mensajes compartidos | `Business/Rules/` |
| Repositorios genéricos (`Query`, `QueryUnfiltered`) y `IUnitOfWork` | `Repositories/` |
| Auditoría y borrado lógico al guardar | `Persistence/Interceptors/AuditableEntityInterceptor.cs` |
| JWT, `[HasPermission]`, permisos evaluados en cada request | `Security/` |
| Errores con `BaseResponse` (400/401/403/404/500) | `Middlewares/`, `Security/Authorization/ApiAuthorizationResultHandler.cs`, `Common/Responses/` |
| `ForbiddenException` (alcance por recurso) | `Common/Exceptions/` |
| Bitácora de errores inesperados, sin contraseñas | `Logs.ErrorLogs` |
| `TimeProvider` inyectable | `Extensions/DependencyInjection.cs` |
| Tests xunit + Moq + FakeTimeProvider | `Apps.Template.Api.Tests/` |
| Contrato con el front y matriz de permisos | `docs/`, `CHANGELOG.md` |

## Estándares para Claude Code

| Archivo | Qué hace |
|---|---|
| `CLAUDE.md` | Reglas innegociables que Claude lee en cada sesión |
| `.claude/skills/arquitectura` | Capas, caso de uso, dónde va cada cosa, errores y HTTP, listados, procesos en segundo plano |
| `.claude/skills/permisos` | Pantallas y operaciones, consulta obligatoria del permiso, migración idempotente, alcance (403) |
| `.claude/skills/pruebas-endpoint` | Tests de Validators, InputPorts y Rules |
| `.claude/skills/migraciones` | Esquema vs datos, SQL idempotente, `Down` con borrado lógico, `sqlcmd` |
| `.claude/skills/contrato-api` | `BaseResponse`, documento para el front, CHANGELOG con versionado del contrato |
| `.claude/hooks/endpoint-nuevo.js` + `.claude/settings.json` | Al agregar un `[Http*]`, recuerda permiso, tests y documentación (requiere Node en el PATH) |
| `.editorconfig` / `.gitattributes` | UTF-8, CRLF en la copia de trabajo y LF en el repo, convenciones de C# |
| `.github/workflows/build-test.yml` | Compila y corre las pruebas en cada PR y push a `DEV` y `main` |

No copiar `settings.local.json` de otro proyecto: son los permisos personales de cada quien (está en
`.gitignore`).

### Piezas que la plantilla todavía no trae

Las skills explican cómo usarlas y, si faltan, cómo agregarlas. La referencia está en Apps.Timeoff.Api:

| Pieza | Para qué | Referencia en Apps.Timeoff.Api |
|---|---|---|
| `FindExpression`, `PageResult`, `PaginatedOutputDTO` | Listados paginados en SQL | `Utils/Filters/`, `Business/Contracts/PaginatedOutputDTO.cs` |
| Búsqueda por palabra con tope | `LIKE` escapado y acotado | `Extensions/SearchExtensions.cs` |
| Correos y reportes Excel | Infraestructura propia de Timeoff | `Apps.Timeoff.Api/.claude/skills/` (`correos`, `reporte-excel`) |

## Mantenerla

Cuando una práctica nueva se consolide en un proyecto, se generaliza aquí (sin nombres ni reglas de
ese sistema) y se vuelve a copiar a los demás.
