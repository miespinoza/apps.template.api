using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public class ModuleOperationSeed
    {
        public static List<ModuleOperationEntity> Data => new()
        {
            new ModuleOperationEntity
            {
                Id = 1,
                ModuleCode = "ADMIN",
                OperationCode = "FULL_ACCESS",

                IsActive = true,

                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
