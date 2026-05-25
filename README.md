"# apps.template.api" 
# Clean Architecture API Template

Template reutilizable para APIs en .NET 10 utilizando:

- Clean Architecture
- Input Ports
- Interactors
- Validators
- Repository Pattern
- JWT Authentication
- Swagger/OpenAPI
- Entity Framework Core
- SQL Server
- Soft Delete
- BaseResponse / Result Pattern
- Middleware global de excepciones
- Arquitectura modular escalable

---

# Requisitos

- .NET 10 SDK
- Visual Studio 2026 o superior

Verificar instalación:

```bash
dotnet --version
```

---

# Instalación del template

Ubicarse en la carpeta raíz del template:

```bash
cd C:\Development\TemplateAPI\Apps.Template.Api
```

Instalar el template:

```bash
dotnet new install .
```

Verificar instalación:

```bash
dotnet new list
```

Debe aparecer:

```txt
Clean Architecture API Template
Short Name: clean-api
```

---

# Crear una nueva API

Ir a la carpeta donde se crearán los proyectos:

```bash
cd C:\Development\Projects
```

Crear nueva API:

```bash
dotnet new clean-api -n Apps.Inventory.Api
```

Esto generará:

```txt
Apps.Inventory.Api/
│
├── Apps.Inventory.Api.slnx
│
└── Apps.Inventory.Api/
    ├── Controllers/
    ├── Business/
    ├── Repositories/
    ├── Security/
    ├── Extensions/
    ├── Middlewares/
    ├── Migrations/
    ├── Program.cs
    └── Apps.Inventory.Api.csproj
```

---

# Restaurar paquetes

```bash
dotnet restore
```

---

# Compilar proyecto

```bash
dotnet build
```

---

# Ejecutar proyecto

```bash
dotnet run
```

---

# Swagger

Al ejecutar el proyecto, Swagger estará disponible en:

```txt
https://localhost:xxxx/swagger
```

---

# Estructura del proyecto

## Controllers

Endpoints HTTP.

---

## Business

Contiene:

- UseCases
- InputPorts
- Interactors
- Validators
- DTOs
- Services

---

## Repositories

Acceso a datos.

---

## Persistence

Configuración de Entity Framework y DbContext.

---

## Security

JWT, Policies, Authorization Handlers.

---

## Middlewares

Middleware global de excepciones.

---

## Extensions

Configuraciones y Dependency Injection.

---

# Arquitectura

La solución utiliza el patrón:

```txt
Controller
    ↓
Interactor
    ↓
Validator
    ↓
InputPort
    ↓
Services
    ↓
Repositories
```

---

# Crear migraciones

```bash
dotnet ef migrations add Initial
```

---

# Aplicar migraciones

```bash
dotnet ef database update
```

---

# Actualizar el template

Después de realizar cambios al template:

## Desinstalar template actual

```bash
dotnet new uninstall .
```

## Reinstalar template

```bash
dotnet new install .
```

---

# Recomendaciones

## NO incluir

Eliminar antes de reinstalar/publicar:

```txt
.vs/
bin/
obj/
```

---

## NO guardar

- cadenas de conexión reales
- secrets
- tokens
- credenciales

---

# Publicar template en GitHub

Puede instalarse directamente desde un repositorio:

```bash
dotnet new install https://github.com/miespinoza/apps.template.api
```

---

# Crear APIs desde el template

Ejemplos:

```bash
dotnet new clean-api -n Apps.Security.Api
dotnet new clean-api -n Apps.Payroll.Api
dotnet new clean-api -n Apps.HR.Api
```

---

# Autor

Miguel Espinoza