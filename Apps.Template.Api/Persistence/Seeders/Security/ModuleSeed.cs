using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public static class ModuleSeed
    {
        public static List<ModuleEntity> Data => new()
        {
            new ModuleEntity
            {
                Id = 1,
                Code = "ADMIN",
                Name = "Administrador",

                Title = "Administrador",
                Subtitle = "Acceso total",
                Description = "Módulo principal de administración",
                Icon = "shield",
                Type = "MENU",
                Url = "/admin",

                IsActive = true,

                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
