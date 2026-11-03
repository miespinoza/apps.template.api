using Apps.Template.Api.AppDomain.Base;
using Apps.Template.Api.AppDomain.Entities.Logs;
using Apps.Template.Api.AppDomain.Entities.RRHH;
using Apps.Template.Api.AppDomain.Entities.Security;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Apps.Template.Api.Persistence.Context
{
    /// <summary>
    /// La auditoría (<c>CreatedAt</c>, <c>CreatedBy</c>, <c>UpdatedAt</c>, <c>UpdatedBy</c>) y el borrado
    /// lógico los aplica <c>AuditableEntityInterceptor</c> al guardar.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Logs
        public virtual DbSet<ErrorLogEntity> ErrorLogs { get; set; }

        // RRHH
        public virtual DbSet<EmployeeEntity> Employees { get; set; }

        // Security
        public virtual DbSet<UserEntity> Users { get; set; }
        public virtual DbSet<ModuleEntity> Modules { get; set; }
        public virtual DbSet<OperationEntity> Operations { get; set; }
        public virtual DbSet<ModuleOperationEntity> ModuleOperations { get; set; }
        public virtual DbSet<UserModuleEntity> UserModules { get; set; }
        public virtual DbSet<UserModuleOperationEntity> UserModuleOperations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cada entidad se configura en Persistence/ExtraConfiguration con IEntityTypeConfiguration.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            ApplySoftDeleteFilter(modelBuilder);
        }

        /// <summary>
        /// Filtro global <c>!IsDeleted</c> en toda <see cref="AuditableEntity"/>. Para ver lo borrado
        /// (por ejemplo, para reactivarlo) usar <c>QueryUnfiltered()</c> del repositorio.
        /// </summary>
        private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
        {
            var method = typeof(AppDbContext).GetMethod(nameof(SetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!;

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
                    method.MakeGenericMethod(entityType.ClrType).Invoke(null, [modelBuilder]);
            }
        }

        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : AuditableEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
