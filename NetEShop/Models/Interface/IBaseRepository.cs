using System.Linq.Expressions;

namespace NetEShop.Models
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<TEntity> GetByIdAsync(object id);
        Task<IEnumerable<TEntity>> GetByListAsync();
        Task<IEnumerable<TEntity>> GetFilteredByLimitAsync(
             int count,
             Expression<Func<TEntity, bool>> filter = null,
             Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
             params Expression<Func<TEntity, object>>[] includes);
        Task<IEnumerable<TEntity>> GetFilteredByLimitAsync(
             int skip,
             int take,
             Expression<Func<TEntity, bool>> filter = null,
             Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
             params Expression<Func<TEntity, object>>[] includes);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<TEntity, bool>> filter = null);
        Task<IEnumerable<TEntity>> Get(Expression<Func<TEntity,bool>> filter,
            Func<IQueryable<TEntity>,IOrderedQueryable<TEntity>> orderby,
            params Expression<Func<TEntity, object>>[] includes);
        Task InsertAsync(TEntity entity);
        Task InsertRangeAsync(IEnumerable<TEntity> entities, bool _save = false);
        void Delete(TEntity entity);
        Task DeleteById(object id);
        void DeleteRange(IEnumerable<TEntity> entities, bool _save = false);
        void Update(TEntity entity);
        void UpdateRange(IEnumerable<TEntity> entities, bool _save = false);
    }
}
