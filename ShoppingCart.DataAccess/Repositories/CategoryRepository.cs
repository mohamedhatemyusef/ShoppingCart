using Microsoft.EntityFrameworkCore;
using ShoppingCart.DataAccess.Data;
using ShoppingCart.Models;
using System.Linq.Expressions;

namespace ShoppingCart.DataAccess.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Category> GetPagedCategories(string? searchTerm, int pageNumber, int pageSize, out int totalItems)
        {
            Expression<Func<Category, bool>>? filter = null;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filter = p => p.Name.Contains(searchTerm);
            }

            return GetPaged(
                filter: filter,
                orderBy: q => q.OrderBy(p => p.Id),
                includeProperties: "",
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalItems: out totalItems
            );
        }

        public void Update(Category category)
        {
            var categoryDb = _context.categories.Include(c => c.Departments)
                .FirstOrDefault(x => x.Id == category.Id);
            if (categoryDb != null)
            {
                categoryDb.Name = category.Name;
                categoryDb.DisplayOrder = category.DisplayOrder;
                if (categoryDb.ImageUrl != null)
                {
                    categoryDb.ImageUrl = category.ImageUrl;
                }
                //categoryDb.CreateDateTime = DateTime.Now;
                //categoryDb.Departments = category.Departments;
            }
        }
    }
}
