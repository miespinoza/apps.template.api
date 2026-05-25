using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.Persistence.Seeders.RRHH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.RRHH
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<EmployeeEntity>
    {
        public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
        {
            builder.ToTable("Employees", "RH");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmployeeCode)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Fullname)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.CreatedBy);

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.UpdatedBy);

            builder.Property(x => x.IsDeleted)
                .IsRequired();

            builder.HasData(EmployeeSeed.Data);
        }
    }
}
