using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Persistence.Seeders.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Auth
{
    public class OperationConfiguration : IEntityTypeConfiguration<OperationEntity>
    {
        public void Configure(EntityTypeBuilder<OperationEntity> builder)
        {
            builder.ToTable("Operations", "Security");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasAlternateKey(x => x.Code);

            builder.HasData(OperationSeed.Data);
        }
    }
}
