# <Nombre del proyecto>

<Una o dos frases: qué hace esta API y para quién.>

API ASP.NET Core (.NET 10, EF Core, SQL Server) basada en la plantilla base: Clean Architecture por
convención de carpetas y vertical slice sobre Interactor / Validator / InputPort. Detalle en la
skill `arquitectura`.

## Comandos

```powershell
dotnet build
dotnet test
dotnet test Apps.Template.Api.Tests/Apps.Template.Api.Tests.csproj --filter "FullyQualifiedName~UseCases.<Área>.<Nombre>"
dotnet ef migrations add <Nombre> --project Apps.Template.Api
```

El CI (`.github/workflows/build-test.yml`) compila y corre las pruebas en cada PR a `DEV` y `main`.
La cadena de conexión y `JwtSettings:SecretKey` no van en `appsettings.json`: en desarrollo, con
`dotnet user-secrets`; en los servidores, con variables de entorno (ver README).

## Reglas innegociables

- **Idioma:** respuestas, comentarios de código nuevos, mensajes al usuario final y documentación,
  en español. Nombres de clases, métodos y propiedades, en inglés.
- **Controllers delgados:** solo pasan ruta o query al DTO y llaman al Interactor. Toda orquestación
  va en un caso de uso completo (Interactor → Validator → InputPort), aunque sea glue code.
- **No modificar Services existentes** para una funcionalidad nueva (ni refactorizar, ni agregar
  métodos a su interfaz): se crea un Service nuevo con su interfaz, aunque duplique lógica. Leer
  métodos existentes está bien. Si reutilizar exige cambiar algo existente, preguntar antes.
- **Endpoint nuevo:** consultar al usuario qué permiso lleva el `[HasPermission]` antes de escribirlo
  (skill `permisos`), escribir los tests del Validator y del InputPort (skill `pruebas-endpoint`) y
  documentar el contrato (skill `contrato-api`). El hook `.claude/hooks/endpoint-nuevo.js` lo recuerda.
- **Autorización:** 403 cuando falta permiso o alcance sobre el recurso, con su código de error.
  Nunca 401: el 401 es de la sesión.
- **Una sola transacción por operación:** el InputPort arma el grafo y el Service lo guarda en una
  llamada.
- **Migraciones:** los datos se siembran con SQL idempotente, nunca con `HasData`; todo `Down` hace
  borrado lógico; nunca se edita una migración aplicada (skill `migraciones`).
- **Contrato con el front:** todo cambio que el front note va en `docs/frontend-*.md` y en el
  `CHANGELOG.md` (skill `contrato-api`).
- Nunca escribir cadenas de conexión ni credenciales en documentos, commits ni respuestas.

## Skills

| Tarea | Skill |
|---|---|
| Caso de uso, endpoint, servicio, entidad, regla, dónde va un archivo | `arquitectura` |
| Permiso de un endpoint, pantalla u operación; alcance por recurso; un 403 | `permisos` |
| Tests de Validators, InputPorts y Rules | `pruebas-endpoint` |
| Migración de esquema o de datos | `migraciones` |
| Documentar un cambio para el front, CHANGELOG, versión | `contrato-api` |

## Lo que ya trae la plantilla

- **Seguridad:** JWT + `[HasPermission]` evaluado en cada request contra la base
  (`PermissionService`, regla pura en `Business/Rules/Security/PermissionRules.cs`). `ADMIN.FULL_ACCESS`
  y `Users.IsDeveloper` pasan siempre; `IsDeveloper` solo se cambia en la base. Todo endpoint exige
  sesión salvo `[AllowAnonymous]` (política por defecto).
- **Errores:** `ExceptionMiddleware` + `ApiAuthorizationResultHandler` + `InvalidModelStateResponse`
  responden siempre `BaseResponse`. `ForbiddenException` ya existe (403 con código propio).
- **Auditoría y borrado lógico:** los aplica `Persistence/Interceptors/AuditableEntityInterceptor.cs`
  al guardar. No asignar `CreatedAt`/`UpdatedBy` a mano. Para reactivar lo borrado, `QueryUnfiltered()`
  (los índices únicos incluyen las filas borradas).
- **Fecha:** `TimeProvider` registrado; en tests, `FakeTimeProvider`.
- **Área de ejemplo:** `RRHH/Employee` (entidad, servicio, caso de uso, endpoint y tests). Reemplazarla
  o borrarla junto con su permiso `EMPLOYEES` en el proyecto real.

## Particularidades de este proyecto

<Lo que no está en la plantilla: áreas de negocio, servicios transversales propios (alcance por
organización, correo, reportes), bases compartidas, trampas conocidas. Mantenerlo corto.>
