using Apps.Template.Api.AppDomain.Base;
using Apps.Template.Api.Security.CurrentUser;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Apps.Template.Api.Persistence.Interceptors
{
    /// <summary>
    /// Llena la auditoría de toda <see cref="AuditableEntity"/> al guardar y convierte el borrado en
    /// borrado lógico. Así nadie asigna <c>CreatedAt</c>/<c>UpdatedBy</c> a mano y un <c>Delete</c> nunca
    /// pierde historia.
    /// </summary>
    public class AuditableEntityInterceptor : SaveChangesInterceptor
    {
        /// <summary>Usuario que se registra cuando no hay sesión (procesos, login, migraciones).</summary>
        public const int SystemUserId = 0;

        private readonly ICurrentUserService _currentUserService;
        private readonly TimeProvider _timeProvider;

        public AuditableEntityInterceptor(ICurrentUserService currentUserService, TimeProvider timeProvider)
        {
            _currentUserService = currentUserService;
            _timeProvider = timeProvider;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplyAudit(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ApplyAudit(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void ApplyAudit(DbContext? context)
        {
            if (context is null)
                return;

            // Hora local, igual que el GETDATE() de las migraciones de datos.
            var now = _timeProvider.GetLocalNow().DateTime;
            var userId = _currentUserService.UserId ?? SystemUserId;

            foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.CreatedBy = userId;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        SetUpdated(entry, now, userId);
                        break;

                    case EntityState.Modified:
                        SetUpdated(entry, now, userId);
                        break;
                }
            }
        }

        private static void SetUpdated(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<AuditableEntity> entry, DateTime now, int userId)
        {
            entry.Entity.UpdatedAt = now;
            entry.Entity.UpdatedBy = userId;

            // Un Update() de una entidad desconectada marca todo como modificado: la creación no se toca.
            entry.Property(x => x.CreatedAt).IsModified = false;
            entry.Property(x => x.CreatedBy).IsModified = false;
        }
    }
}
