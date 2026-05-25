using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public class UserModuleSeed
    {
        public static List<UserModuleEntity> Data => new()
        {
            new UserModuleEntity
            {
                Id = 1,

                UserId = 1,
                ModuleCode = "ADMIN",

                IsActive = true,

                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
