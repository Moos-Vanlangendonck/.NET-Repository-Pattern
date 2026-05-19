using Microsoft.EntityFrameworkCore;
using Roadmore_API_core_v1.DbContexts;
using System.Linq.Expressions;

namespace xxx.Repository
{
    public class CoreRepository
    {
        public class Repository<TEntity, TContext> : IRepository<TEntity, TContext>
        where TEntity : class
        where TContext : DbContext
        {
            protected TContext context { get; private set; }

            public Repository(IApiDbContextProvider _context)
            {
                context = _context.Get<TContext>()
                    ?? throw new InvalidOperationException($"DbContext of type {typeof(TEntity).Name} is not registered");
            }

            public async Task<TEntity?> GetById(int id)
            {
                var query = context.Set<TEntity>().AsQueryable();

                var navigationProperties = context.Model
                    .FindEntityType(typeof(TEntity))?
                    .GetNavigations()
                    .Select(n => n.Name);

                if (navigationProperties != null)
                {
                    foreach (var prop in navigationProperties)
                    {
                        query = query.Include(prop);
                    }
                }

                return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            }

            public async Task<IEnumerable<TEntity>> GetAll()
            {
                var query = context.Set<TEntity>().AsQueryable();

                var navigationProperties = context.Model
                    .FindEntityType(typeof(TEntity))?
                    .GetNavigations()
                    .Select(n => n.Name);

                if (navigationProperties != null)
                {
                    foreach (var prop in navigationProperties)
                    {
                        query = query.Include(prop);
                    }
                }

                return await query.ToListAsync();
            }

            public async Task Insert(TEntity entity)
            {
                await context.Set<TEntity>().AddAsync(entity);
            }

            public async Task Update(TEntity entity)
            {
                context.Entry(entity).State = EntityState.Modified;
                await Save();
            }

            public Task<int> Save(CancellationToken cancellationToken = default)
            {
                return context.SaveChangesAsync(cancellationToken);
            }

            public async Task<List<TEntity>> GetByCondition(Expression<Func<TEntity, bool>> predicate)
            {
                return await context.Set<TEntity>().Where(predicate).ToListAsync();
            }

            public void Delete(TEntity entity)
            {
                Set().Remove(entity);
            }

            protected DbSet<TEntity> Set()
            {
                return context.Set<TEntity>();
            }

        }
    }
}
