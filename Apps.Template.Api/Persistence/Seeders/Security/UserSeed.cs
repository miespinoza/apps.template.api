using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public class UserSeed
    {
        public static List<UserEntity> Data => new()
        {
            new UserEntity
            {
                Id = 1,
                EmployeeId = 1,
                Username = "admin",
                Credential = "$2a$11$9x4Yqfs2QBuAlMv5Ko023em.9mcNXuGyKSvus7Lm2A/de6zt8zAKC", // Admin123*
                IsActive = true,
                IsDeveloper = false,
                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
