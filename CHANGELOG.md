# Changelog

Cambios del **contrato HTTP** con el front. Formato [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/)
y versionado semántico del contrato (skill `contrato-api`). La versión se refleja en `<Version>` del `.csproj`.

## [Unreleased]

## [1.0.0] - 2026-11-03

Primera versión con contrato documentado ([docs/frontend-seguridad.md](docs/frontend-seguridad.md)).
Respecto de la plantilla anterior rompe el contrato en los puntos marcados con **(rompe)**.

### Agregado

- Catálogo de permisos por pantalla: `USERS`, `MODULES`, `OPERATIONS`, `USER_PERMISSIONS` y
  `EMPLOYEES`, con las operaciones `CREATE` y `EDIT` ([matriz](docs/matriz-permisos.md)).
- Respuesta `BaseResponse` en el 401 (`UNAUTHORIZED`) y el 403 (`FORBIDDEN`) del framework.
- Respuesta `BaseResponse` con `VALIDATION_ERROR` cuando el body no es JSON válido o un campo trae
  otro tipo (antes, ProblemDetails en inglés).
- Código `INVALID_CREDENTIALS` para el login fallido.
- `email` en la respuesta del alta de colaborador.

### Cambiado

- **(rompe)** El login fallido responde `INVALID_CREDENTIALS` en lugar de `UNAUTHORIZED` (sigue en 400).
- **(rompe)** El alta de colaboradores pasa de `POST /api/rh/Employees/Create` a `POST /api/rh/employees` y
  exige `EMPLOYEES.CREATE` (antes no pedía ni sesión).
- **(rompe)** Catálogos de seguridad: piden el permiso de su pantalla en lugar de `ADMIN.FULL_ACCESS`.
  El menú (`modules/hierarchy/logged`) solo pide sesión y devuelve exactamente lo que la API concede.
- **(rompe)** Asignar operaciones a un usuario pide `USER_PERMISSIONS.EDIT` (antes
  `USER_PERMISSIONS.ASSIGN_MODULE`, que no existía en la base).
- **(rompe)** `POST /api/security/module` rechaza con 400 si alguna operación no existe; se quitó
  `invalidOperationCodes` de la respuesta.
- **(rompe)** `POST /api/security/auth` ya no recibe `isDeveloper`: el usuario nunca nace desarrollador.
- Quitar una pantalla a un usuario también quita sus operaciones sobre ella.
- Las validaciones con base de datos se movieron al Validator: los errores se acumulan en un solo
  400 (unidos con ` | `) en lugar de cortar en el primero.
- Alta de usuario: contraseña de 8 a 72 caracteres con letras y números; nombre de usuario sin espacios.
- Alta de colaborador: valida formato de correo y que código y correo no estén repetidos.
- Un 500 responde un mensaje genérico, sin el mensaje ni el tipo de la excepción; el detalle queda en
  la bitácora con el `traceId`.

### Corregido

- `ADMIN.FULL_ACCESS` no pasaba los endpoints que no lo listaban: el admin recibía 403 al crear
  usuarios y al asignar permisos.
- Volver a asignar una pantalla, operación o par del catálogo que se había quitado daba 500 (chocaba
  con el índice único); ahora reactiva la fila.
- Guardar un módulo hacía varios `SaveChanges`: un fallo dejaba el módulo guardado a medias.
- La bitácora de errores guardaba el body con contraseñas en claro; ahora las oculta y solo registra
  errores inesperados (500).
- La auditoría (`CreatedBy`, `UpdatedAt`, `UpdatedBy`) no se llenaba; ahora la llena un interceptor
  al guardar, y un `Delete` sobre una entidad auditable es borrado lógico.

### Eliminado

- `GET /WeatherForecast` (resto de la plantilla de Visual Studio).

### Base de datos

- `RemoveHasDataSeeds`: saca `HasData` del modelo. No cambia la base (Up y Down vacíos a propósito).
- `SeedSecurityPermissionsCatalog`: SQL idempotente que siembra las pantallas, operaciones y pares del
  catálogo y se los asigna al admin. Down con borrado lógico.
