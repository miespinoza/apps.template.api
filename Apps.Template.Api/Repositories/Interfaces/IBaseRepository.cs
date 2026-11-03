namespace Apps.Template.Api.Repositories.Interfaces
{
    /// <summary>
    /// Repositorio genérico de escritura. Nada se guarda hasta <see cref="IUnitOfWork.SaveChangesAsync"/>:
    /// el Service arma todo el grafo y guarda una sola vez (una transacción por operación).
    /// </summary>
    public interface IBaseRepository<TEntity> : IReadonlyRepository<TEntity> where TEntity : class
    {
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
        void Update(TEntity entity);
        void UpdateRange(IEnumerable<TEntity> entities);

        /// <summary>En una <c>AuditableEntity</c> es borrado lógico (lo convierte el interceptor de auditoría).</summary>
        void Delete(TEntity entity);

        /// <inheritdoc cref="Delete"/>
        void DeleteRange(IEnumerable<TEntity> entities);
    }
}
