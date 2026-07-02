using System.Linq.Expressions;

namespace BackendProject.DataAccess.Abstract
{
    public interface IRepositoryBase<TEntity> where TEntity : class, new()
    {
        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<IEnumerable<TEntity>> GetByFilterAsync(Expression<Func<TEntity, bool>> filter);

        Task AddAsync(TEntity entity);

        void Update(TEntity entity); 

        void Delete(TEntity entity);
    }
}