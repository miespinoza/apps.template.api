using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Persistence.Seeders.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Auth
{
    public class ModuleOperationConfiguration : IEntityTypeConfiguration<ModuleOperationEntity>
    {
        public void Configure(EntityTypeBuilder<ModuleOperationEntity> builder)
        {
            builder.ToTable("ModuleOperations", "Security");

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
                x.ModuleCode,
                x.OperationCode
            }).IsUnique();

            builder.HasOne(x => x.Module)
                .WithMany(x => x.ModuleOperations)
                .HasPrincipalKey(x => x.Code)
                .HasForeignKey(x => x.ModuleCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Operation)
                .WithMany(x => x.ModuleOperations)
                .HasPrincipalKey(x => x.Code)
                .HasForeignKey(x => x.OperationCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(ModuleOperationSeed.Data);
        }
    }
}
