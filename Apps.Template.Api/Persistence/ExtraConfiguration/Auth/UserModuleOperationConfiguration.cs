using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Persistence.Seeders.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Auth
{
    public class UserModuleOperationConfiguration : IEntityTypeConfiguration<UserModuleOperationEntity>
    {
        public void Configure(EntityTypeBuilder<UserModuleOperationEntity> builder)
        {
            builder.ToTable("UserModuleOperations", "Security");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ModuleCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.OperationCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.UserId,
                x.ModuleCode,
                x.OperationCode
            }).IsUnique();

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserModuleOperations)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UserModule)
                .WithMany(x => x.UserModuleOperations)
                .HasPrincipalKey(x => new
                {
                    x.UserId,
                    x.ModuleCode
                })
                .HasForeignKey(x => new
                {
                    x.UserId,
                    x.ModuleCode
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ModuleOperation)
                .WithMany()
                .HasPrincipalKey(x => new
                {
                    x.ModuleCode,
                    x.OperationCode
                })
                .HasForeignKey(x => new
                {
                    x.ModuleCode,
                    x.OperationCode
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(UserModuleOperationSeed.Data);
        }
    }
}
