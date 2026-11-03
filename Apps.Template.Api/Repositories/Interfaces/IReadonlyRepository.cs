using System.Linq.Expressions;

namespace Apps.Template.Api.Repositories.Interfaces
{
    /// <summary>
    /// Repositorio genérico de lectura. Nunca se crea un repositorio por entidad: los Services componen
    /// sus consultas sobre <see cref="Query"/>.
    /// </summary>
    public interface IReadonlyRepository<TEntity> where TEntity : class
    {
        /// <summary>Consulta sin seguimiento, con el filtro de borrado lógico aplicado.</summary>
        IQueryable<TEntity> Query();

        /// <summary>
        /// Consulta sin seguimiento que incluye lo borrado lógicamente. Para reactivar un registro en
        /// lugar de insertarlo de nuevo (y chocar con su índice único).
        /// </summary>
        IQueryable<TEntity> QueryUnfiltered();

        Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
