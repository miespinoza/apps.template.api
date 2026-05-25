using Apps.Template.Api.AppDomain.Entities.Security;
using Apps.Template.Api.Persistence.Seeders.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Auth
{
    public class ModuleConfiguration : IEntityTypeConfiguration<ModuleEntity>
    {
        public void Configure(EntityTypeBuilder<ModuleEntity> builder)
        {
            builder.ToTable("Modules", "Security");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.ParentCode)
                .HasMaxLength(100);

            builder.Property(x => x.Order)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Subtitle)
                .HasMaxLength(300);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.Icon)
                .HasMaxLength(200);

            builder.Property(x => x.Type)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Url)
                .HasMaxLength(500);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasPrincipalKey(x => x.Code)
                .HasForeignKey(x => x.ParentCode)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasAlternateKey(x => x.Code);

            builder.HasData(ModuleSeed.Data);
        }
    }
}
