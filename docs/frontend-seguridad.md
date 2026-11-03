# Seguridad: sesión, permisos y catálogo (contrato para el front)

## Qué cambió y por qué

La autorización ahora funciona por **pantallas y operaciones** sembradas en la base. Cada endpoint
pide un permiso concreto (`MODULO` o `MODULO.OPERACION`), y los errores de sesión y de permiso llegan
con la misma forma que el resto de las respuestas: 401 solo cuando la sesión no sirve y 403 cuando
falta permiso. Antes, la mayoría de los permisos no existían en la base y el 401/403 llegaba sin
cuerpo.

## Forma de las respuestas

```json
{ "success": true, "code": "OK", "message": "…", "response": { }, "error": null }
```

```json
{
  "success": false,
  "code": "VALIDATION_ERROR",
  "message": "Primer error. | Segundo error.",
  "response": null,
  "error": { "success": false, "code": "VALIDATION_ERROR", "message": "…", "errors": ["BusinessException"], "traceId": "…" }
}
```

| HTTP | `code` | Cuándo | Qué hace el front |
|---|---|---|---|
| 400 | `VALIDATION_ERROR` | El Validator rechazó, o el body no es JSON válido / un campo tiene otro tipo | Muestra `message` |
| 400 | `INVALID_CREDENTIALS` | Login con usuario o contraseña incorrectos | Muestra `message` en el login |
| 401 | `UNAUTHORIZED` | Sin token, token vencido o inválido | **Cierra la sesión** |
| 403 | `FORBIDDEN` | Sesión válida sin el permiso del endpoint | Avisa; **no** cierra sesión |
| 404 | `NOT_FOUND` | El recurso no existe | Avisa |
| 500 | `INTERNAL_ERROR` | Error inesperado. `errors` llega vacío; `traceId` sirve a soporte | Muestra `message` y el `traceId` |

Mensajes fijos:

| `code` | `message` |
|---|---|
| `UNAUTHORIZED` | Tu sesión no es válida o ya venció. Inicia sesión de nuevo. |
| `FORBIDDEN` | No tienes permiso para realizar esta acción. Solicita el acceso al administrador. |
| `INVALID_CREDENTIALS` | Usuario o contraseña incorrectos. |
| `INTERNAL_ERROR` | Ocurrió un error inesperado. Intenta de nuevo y, si el problema continúa, comunícate con soporte indicando el código de seguimiento. |
| `VALIDATION_ERROR` (formato) | La solicitud no tiene el formato esperado. Revisa estos campos: `<campos>`. — o, sin campos: La solicitud no tiene el formato esperado o viene vacía. |

## Permisos

El string viaja tal cual: `MODULO` (ver la pantalla) o `MODULO.OPERACION` (una acción). Un usuario
con `ADMIN.FULL_ACCESS` pasa todo. El menú (`modules/hierarchy/logged`) devuelve exactamente lo que
la API concede, así que el front puede habilitar pantallas y botones a partir de él.

| Pantalla (ruta del front) | Ver | Acciones |
|---|---|---|
| Usuarios (`/security/users`) | `USERS` | `USERS.CREATE`, `USERS.EDIT` |
| Módulos (`/security/modules`) | `MODULES` | `MODULES.CREATE`, `MODULES.EDIT` |
| Operaciones (`/security/operations`) | `OPERATIONS` | `OPERATIONS.CREATE`, `OPERATIONS.EDIT` |
| Permisos de usuario (`/security/user-permissions`) | `USER_PERMISSIONS` | `USER_PERMISSIONS.EDIT` |
| Colaboradores (`/rh/employees`) | `EMPLOYEES` | `EMPLOYEES.CREATE`, `EMPLOYEES.EDIT` |

Detalle por endpoint en [matriz-permisos.md](matriz-permisos.md).

## Endpoints

### `POST /api/security/auth/login` — anónimo

```json
{ "username": "admin", "password": "…" }
```

Respuesta (`message`: "Autenticación realizada correctamente."):

```json
{ "token": "eyJ…", "expiresAt": "2026-11-03T16:00:00Z", "userId": 1, "employeeId": 1, "username": "admin", "isDeveloper": false }
```

`expiresAt` está en UTC y coincide con el vencimiento del token. Errores: "El usuario es requerido.",
"La contraseña es requerida." (`VALIDATION_ERROR`); "Usuario o contraseña incorrectos."
(`INVALID_CREDENTIALS`).

### `POST /api/security/auth` — `USERS.CREATE`

```json
{ "employeeId": 2, "username": "aruiz", "password": "Prueba123" }
```

Respuesta (`message`: "Usuario creado correctamente."): `{ "id": 2, "employeeId": 2, "username": "aruiz", "isActive": true }`.
El usuario nace activo y sin privilegio de desarrollador; `isDeveloper` ya no se recibe (si llega, se ignora).

Errores (`VALIDATION_ERROR`):

- El colaborador es requerido.
- El nombre de usuario es requerido. / El nombre de usuario no puede tener más de 100 caracteres. / El nombre de usuario no puede tener espacios.
- La contraseña es requerida. / La contraseña debe tener entre 8 y 72 caracteres. / La contraseña debe combinar letras y números.
- El colaborador indicado no existe.
- El colaborador ya tiene un usuario. Cada colaborador puede tener un solo usuario.
- El nombre de usuario `<username>` ya está en uso. Elige otro.

### `POST /api/rh/employees` — `EMPLOYEES.CREATE`

```json
{ "employeeCode": "EMP002", "fullname": "Ana Ruiz", "email": "ana@empresa.com" }
```

Respuesta (`message`: "Colaborador creado correctamente."):
`{ "id": 2, "employeeCode": "EMP002", "fullname": "Ana Ruiz", "email": "ana@empresa.com", "message": "…" }`.

Errores (`VALIDATION_ERROR`):

- El código del colaborador es requerido. / … no puede tener más de 50 caracteres.
- El nombre del colaborador es requerido. / … no puede tener más de 200 caracteres.
- El correo del colaborador es requerido. / … no puede tener más de 200 caracteres.
- El correo del colaborador no tiene un formato válido. Revisa que tenga la forma nombre@dominio.com.
- Ya existe un colaborador con el código `<código>`. Usa otro código.
- Ya existe un colaborador con el correo `<correo>`. Usa otro correo.

### `POST /api/security/module` — `MODULES.CREATE` o `MODULES.EDIT`

Crea (sin `id`) o edita (con `id`). `operationCodes` es la **lista completa** de operaciones del
módulo: lo que no venga se quita del módulo.

```json
{
  "id": null, "code": "CUSTOMERS", "parentCode": null, "name": "Clientes", "title": "Clientes",
  "subtitle": "", "description": "", "icon": "users", "type": "MENU", "url": "/customers",
  "order": 10, "isActive": true, "operationCodes": ["CREATE", "EDIT"]
}
```

Respuesta: los datos del módulo y `message` ("Módulo creado correctamente." / "Módulo actualizado correctamente.").

Errores (`VALIDATION_ERROR`):

- El código del módulo es requerido. / El código del módulo no puede tener más de 100 caracteres. / El código del módulo no puede contener puntos.
- El nombre del módulo es requerido. / El título del módulo es requerido. / El tipo del módulo es requerido. (y sus topes de largo)
- El orden no puede ser menor a cero.
- El módulo no puede ser padre de sí mismo.
- El módulo que intentas editar no existe.
- El código de un módulo no se puede cambiar. Crea un módulo nuevo si necesitas otro código.
- Ya existe un módulo con el código `<código>`.
- El módulo padre indicado no existe.
- El módulo padre no puede ser uno de los submódulos de este módulo.
- Estas operaciones no existen o están inactivas: `<códigos>`. Revisa el catálogo de operaciones.

### `POST /api/security/operation` — `OPERATIONS.CREATE` o `OPERATIONS.EDIT`

```json
{ "id": null, "code": "APPROVE", "name": "Aprobar", "isActive": true }
```

Errores (`VALIDATION_ERROR`): "El código de la operación es requerido.", "El código de la operación no
puede contener puntos.", "El nombre de la operación es requerido.", "Ya existe una operación con el
código `<código>`.", "La operación que intentas editar no existe.", "El código de una operación no se
puede cambiar. Crea una operación nueva si necesitas otro código."

### Consultas del catálogo

| Endpoint | Permiso (cualquiera) | Respuesta |
|---|---|---|
| `GET /api/security/modules/all` | `MODULES`, `USER_PERMISSIONS` | `{ "items": [módulo] }` (activos) |
| `GET /api/security/modules/hierarchy` | `MODULES`, `USER_PERMISSIONS` | `{ "modules": [árbol con children y operations] }` |
| `GET /api/security/modules/{code}` | `MODULES`, `USER_PERMISSIONS` | módulo con `operationCodes`. 404: "No se encontró el módulo indicado." |
| `GET /api/security/operations/all` | `OPERATIONS`, `MODULES`, `USER_PERMISSIONS` | `{ "items": [operación] }` (activas) |
| `GET /api/security/modules/hierarchy/logged` | solo sesión | menú del usuario |

Cada operación del árbol trae `permissions` con el string exacto (`"USERS.CREATE"`).

### `POST /api/security/users/modules` — `USER_PERMISSIONS.EDIT`

```json
{ "userId": 2, "moduleCode": "USERS", "remove": false }
```

Con `remove: true` quita la pantalla **y todas las operaciones del usuario sobre ella**. Volver a
asignarla no devuelve esas operaciones: se asignan de nuevo.

Respuesta: `{ "userId": 2, "moduleCode": "USERS", "isActive": true, "message": "…" }` ("Módulo
asignado al usuario correctamente." / "Módulo quitado al usuario correctamente.").

Errores (`VALIDATION_ERROR`): "El usuario es requerido.", "El código del módulo es requerido.", "El
usuario indicado no existe o está inactivo.", "El módulo indicado no existe.", "El usuario ya tiene
asignado este módulo.", "El usuario no tiene asignado este módulo, no hay nada que quitar."

### `POST /api/security/users/modules/operations` — `USER_PERMISSIONS.EDIT`

```json
{ "userId": 2, "moduleCode": "USERS", "operationCode": "CREATE", "remove": false }
```

Respuesta: `{ "userId": 2, "moduleCode": "USERS", "operationCode": "CREATE", "isActive": true, "message": "…" }`
("Operación asignada al usuario correctamente." / "Operación quitada al usuario correctamente.").

Errores (`VALIDATION_ERROR`): los de campos requeridos, "El usuario indicado no existe o está
inactivo.", "El módulo indicado no existe.", "La operación indicada no existe.", "La operación
`<OP>` no pertenece al módulo `<MOD>`. Agrégala primero al módulo.", "El usuario no tiene asignado el
módulo. Asigna primero el módulo y después sus operaciones.", "El usuario ya tiene asignada esta
operación.", "El usuario no tiene asignada esta operación, no hay nada que quitar."

## Antes y ahora

| Antes | Ahora |
|---|---|
| 401/403 sin cuerpo | `BaseResponse` con `UNAUTHORIZED` / `FORBIDDEN` |
| Login fallido: código `UNAUTHORIZED` (400) | Código `INVALID_CREDENTIALS` (400) |
| Body inválido: ProblemDetails en inglés | `BaseResponse` con `VALIDATION_ERROR` en español |
| 500 con el mensaje interno de la excepción | Mensaje genérico, `errors` vacío y `traceId` |
| `POST /api/rh/Employees/Create` sin permiso | `POST /api/rh/employees` con `EMPLOYEES.CREATE` |
| `POST /api/security/auth` aceptaba `isDeveloper` | Se ignora; el usuario nunca nace desarrollador |
| `SaveModule` devolvía `invalidOperationCodes` y guardaba lo válido | Rechaza con 400 si alguna operación no existe; el campo ya no viene |
| Los catálogos y el menú pedían `ADMIN.FULL_ACCESS` | Permisos por pantalla; el menú solo pide sesión |
| Los errores de regla usaban `VALIDATION_ERROR` desde el InputPort | Igual código, pero ahora salen del Validator y se acumulan (varios mensajes unidos con ` \| `) |

## Qué tiene que ajustar el front

- [ ] Cerrar sesión **solo** con 401; con 403 mostrar el aviso y quedarse en la pantalla.
- [ ] Mostrar `INVALID_CREDENTIALS` en el login (antes llegaba como `UNAUTHORIZED` con 400).
- [ ] Cambiar la ruta del alta de colaboradores a `POST /api/rh/employees`.
- [ ] Dejar de enviar `isDeveloper` al crear usuarios.
- [ ] En el alta de módulos, dejar de leer `invalidOperationCodes` y mostrar el 400.
- [ ] Armar el menú y habilitar botones con `modules/hierarchy/logged` (`operations[].permissions`).
- [ ] Al quitar una pantalla a un usuario, refrescar sus operaciones: también se quitaron.
- [ ] En un 500, mostrar el `traceId` para que el usuario se lo pase a soporte.
