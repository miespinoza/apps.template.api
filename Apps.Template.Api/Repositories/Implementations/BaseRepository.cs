using Apps.Template.Api.Persistence.Context;
using Apps.Template.Api.Repositories.Interfaces;

namespace Apps.Template.Api.Repositories.Implementations
{
    public class BaseRepository<TEntity> : ReadonlyRepository<TEntity>, IBaseRepository<TEntity>
        where TEntity : class
    {
        public BaseRepository(AppDbContext context) : base(context)
        {
        }
        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(entity, cancellationToken);
        }

        public async Task AddRange(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await DbSet.AddRangeAsync(entities, cancellationToken);
        }

        public void Delete(TEntity entity)
        {
            DbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            DbSet.RemoveRange(entities);
        }

        public void Update(TEntity entity)
        {
            DbSet.Update(entity);
        }

        public void UpdateRange(IEnumerable<TEntity> entities)
        {
            DbSet.UpdateRange(entities);
        }
    }
}
