using Apps.Template.Api.AppDomain.Base;
using Apps.Template.Api.AppDomain.Entities.Logs;
using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.AppDomain.Entities.Security;
using Microsoft.EntityFrameworkCore;

namespace Apps.Template.Api.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        // Logs
        public virtual DbSet<ErrorLogEntity> ErrorLogs { get; set; }

        // RRHH
        public virtual DbSet<EmployeeEntity> Employees { get; set; }

        // AUTH
        public virtual DbSet<UserEntity> Users { get; set; }
        public virtual DbSet<ModuleEntity> Modules { get; set; }
        public virtual DbSet<OperationEntity> Operations { get; set; }
        public virtual DbSet<ModuleOperationEntity> ModuleOperations { get; set; }
        public virtual DbSet<UserModuleEntity> UserModules { get; set; }
        public virtual DbSet<UserModuleOperationEntity> UserOperations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Exta configurations with IEntityTypeConfigurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            ApplySoftDeleteFilter(modelBuilder);
        }

        private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
        {
            foreach(var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
                    continue;

                var method = typeof(AppDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[] { modelBuilder });
            }
        }

        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : AuditableEntity
        {
            modelBuilder
                .Entity<TEntity>()
                .HasQueryFilter(x => !x.IsDeleted);

        }
    }
}
