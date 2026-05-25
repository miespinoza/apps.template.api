using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public class UserModuleOperationSeed
    {
        public static List<UserModuleOperationEntity> Data => new()
        {
            new UserModuleOperationEntity
            {
                Id = 1,

                UserId = 1,
                ModuleCode = "ADMIN",
                OperationCode = "FULL_ACCESS",

                IsActive = true,

                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
