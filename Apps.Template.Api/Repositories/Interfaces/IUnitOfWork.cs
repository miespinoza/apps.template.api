namespace Apps.Template.Api.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        /// <summary>
        /// Guarda todo lo pendiente en una transacción. Lo llama el Service una sola vez por operación,
        /// nunca el InputPort varias veces.
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>Descarta los cambios pendientes sin guardarlos (por ejemplo, tras un error del request).</summary>
        void DiscardChanges();

        /// <summary>
        /// Transacción explícita: solo cuando una operación necesita varios SaveChanges que no se pueden
        /// unir (procesos por lotes). Lo normal es un solo SaveChanges.
        /// </summary>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
