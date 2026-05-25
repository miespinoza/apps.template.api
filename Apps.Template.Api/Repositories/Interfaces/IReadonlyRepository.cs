using System.Linq.Expressions;

namespace Apps.Template.Api.Repositories.Interfaces
{
    public interface IReadonlyRepository <TEntity> where TEntity : class
    {
        IQueryable<TEntity> Query();
        Task<TEntity> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
