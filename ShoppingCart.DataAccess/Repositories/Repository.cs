using Microsoft.EntityFrameworkCore;
using ShoppingCart.DataAccess.Data;
using System.Linq.Expressions;

namespace ShoppingCart.DataAccess.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private DbSet<T> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        #region CRUD Operations
        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entity)
        {
            _dbSet.RemoveRange(entity);
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? predicate = null, string? includePrperties = null)
        {
            IQueryable<T> query = _dbSet;
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (includePrperties != null)
            {
                foreach (var item in includePrperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }
            return query.ToList();
        }

        public IEnumerable<T> GetPaged(Expression<Func<T, bool>>? filter, Func<IQueryable<T>,
            IOrderedQueryable<T>>? orderBy, string? includeProperties,
            int pageNumber, int pageSize, out int totalItems)
        {
            IQueryable<T> query = _dbSet;

            // Apply filter (for search)
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Include related entities
            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            totalItems = query.Count(); // for pagination UI

            // Order and paginate
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public T GetT(Expression<Func<T, bool>> predicate, string? includePrperties = null)
        {
            IQueryable<T> query = _dbSet;
            query = query.Where(predicate);
            if (includePrperties != null)
            {
                foreach (var item in includePrperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }
            return query.FirstOrDefault();
        }


        #endregion
    }
}
