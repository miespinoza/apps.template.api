using Apps.Template.Api.AppDomain.Entities.Security;

namespace Apps.Template.Api.Persistence.Seeders.Security
{
    public class OperationSeed
    {
        public static List<OperationEntity> Data => new()
        {
            new OperationEntity
            {
                Id = 1,
                Code = "FULL_ACCESS",
                Name = "Acceso total",
                IsActive = true,

                CreatedAt = SeedConstants.CreatedAt,
                IsDeleted = false
            }
        };
    }
}
