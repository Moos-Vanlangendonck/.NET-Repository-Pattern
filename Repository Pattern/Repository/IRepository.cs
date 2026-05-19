using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace xxx.Repository
{
    public interface IRepository<TEntity, TContext>
        where TEntity : class
        where TContext : DbContext
    {
        Task<TEntity?> GetById(int id);
        Task<IEnumerable<TEntity>> GetAll();
        Task Insert(TEntity entity);
        Task Update(TEntity entity);
        void Delete(TEntity entity);
        Task<List<TEntity>> GetByCondition(Expression<Func<TEntity, bool>> predicate);

        Task<int> Save(CancellationToken cancellationToken = default);
    }

}
