using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Persistence.Seeders.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Auth
{
    public class UserModuleConfiguration : IEntityTypeConfiguration<UserModuleEntity>
    {
        public void Configure(EntityTypeBuilder<UserModuleEntity> builder)
        {
            builder.ToTable("UserModules", "Security");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ModuleCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.UserId,
                x.ModuleCode
            }).IsUnique();

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserModules)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Module)
                .WithMany()
                .HasPrincipalKey(x => x.Code)
                .HasForeignKey(x => x.ModuleCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasAlternateKey(x => new
            {
                x.UserId,
                x.ModuleCode
            });

            builder.HasData(UserModuleSeed.Data);
        }
    }
}
