using Microsoft.EntityFrameworkCore;
using NetEShop.Data;
using NetEShop.Models;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace NetEShop.Models
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<TEntity>> GetByListAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetFilteredByLimitAsync(
            int count,
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = orderBy(query);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.Take(count).ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetFilteredByLimitAsync(
             int skip,
             int take,
             Expression<Func<TEntity, bool>> filter = null,
             Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
             params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = orderBy(query);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.Skip(skip).Take(take).ToListAsync();
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> filter = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            return await query.CountAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _dbSet.CountAsync();
        }

        public async Task InsertAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task InsertRangeAsync(IEnumerable<TEntity> entities, bool _save = false)
        {
            await _dbSet.AddRangeAsync(entities);
            if (_save)
            {
                await _context.SaveChangesAsync();
            }
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Attach(entity);
            _dbSet.Remove(entity);
        }

        public async Task DeleteById(object id)
        {
            TEntity entity = await GetByIdAsync(id);
            _dbSet.Attach(entity);
            _dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<TEntity> entities, bool _save = false)
        {
            _dbSet.RemoveRange(entities);
            if (_save)
            {
                _context.SaveChanges();
            }
        }

        public void Update(TEntity entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void UpdateRange(IEnumerable<TEntity> entities, bool _save = false)
        {
            foreach(var item in entities)
            {
                _dbSet.Attach(item);
                _context.Entry(item).State = EntityState.Modified;
            }
            if (_save)
            {
                _context.SaveChanges();
            }
        }

    }
}
