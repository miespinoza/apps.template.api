using Apps.Template.Api.AppDomain.Entities.RRHH;

namespace Apps.Template.Api.Persistence.Seeders.RRHH
{
    public static class EmployeeSeed
    {
        public static List<EmployeeEntity> Data => new()
        {
            new EmployeeEntity
            {
                Id = 1,
                EmployeeCode = "ADMIN001",
                Fullname = "Administrador General",
                Email = "admin@timeoff.local",
                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
