using Apps.Template.Api.AppDomain.Entities.Logs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apps.Template.Api.Persistence.ExtraConfiguration.Logs
{
    public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLogEntity>
    {
        public void Configure(EntityTypeBuilder<ErrorLogEntity> builder)
        {
            builder.ToTable("ErrorLogs", "Logs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TraceId)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Path)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.Method)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.ExceptionType)
                .HasMaxLength(300)
                .IsRequired();

            builder.Property(x => x.Message)
                .HasMaxLength(2000)
                .IsRequired();

            builder.Property(x => x.StackTrace)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.RequestBody)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.UserName)
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}
