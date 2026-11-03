# Matriz de permisos

Qué permiso pide cada endpoint y por qué. `[HasPermission(a, b)]` es OR; `ADMIN.FULL_ACCESS` pasa
siempre sin listarlo. **+ alcance** marca los endpoints que además comprueban acceso al registro
(ninguno todavía en la plantilla). Se actualiza en el mismo cambio que agrega o cambia un permiso
(skill `permisos`).

## Usuarios — `USERS`

| Verbo | Endpoint | Por qué va aquí |
|---|---|---|
| `CREATE` | `POST /api/security/auth` | Alta de usuario desde la pantalla de usuarios |

## Módulos — `MODULES`

| Verbo | Endpoint | Por qué va aquí |
|---|---|---|
| (lectura) | `GET /api/security/modules/all`, `modules/hierarchy`, `modules/{code}` | Listado y detalle en la pantalla de módulos (también `USER_PERMISSIONS`) |
| (lectura) | `GET /api/security/operations/all` | El alta de módulos elige operaciones del catálogo |
| `CREATE` / `EDIT` | `POST /api/security/module` | El mismo endpoint guarda altas y ediciones |

## Operaciones — `OPERATIONS`

| Verbo | Endpoint | Por qué va aquí |
|---|---|---|
| (lectura) | `GET /api/security/operations/all` | Listado de la pantalla de operaciones |
| `CREATE` / `EDIT` | `POST /api/security/operation` | El mismo endpoint guarda altas y ediciones |

## Permisos de usuario — `USER_PERMISSIONS`

| Verbo | Endpoint | Por qué va aquí |
|---|---|---|
| (lectura) | `GET /api/security/modules/all`, `modules/hierarchy`, `modules/{code}`, `operations/all` | La pantalla necesita el catálogo para saber qué asignar |
| `EDIT` | `POST /api/security/users/modules` | Asignar o quitar una pantalla (quitarla quita sus operaciones) |
| `EDIT` | `POST /api/security/users/modules/operations` | Asignar o quitar una operación |

## Colaboradores — `EMPLOYEES`

| Verbo | Endpoint | Por qué va aquí |
|---|---|---|
| `CREATE` | `POST /api/rh/employees` | Alta de colaborador |

## Sin permiso de pantalla

| Endpoint | Regla |
|---|---|
| `POST /api/security/auth/login` | Anónimo |
| `GET /api/security/modules/hierarchy/logged` | Solo sesión: es el menú del propio usuario |

Todo endpoint sin atributo exige sesión (política por defecto): olvidar el `[HasPermission]` no lo
deja abierto, pero sí accesible a cualquier usuario con sesión.
