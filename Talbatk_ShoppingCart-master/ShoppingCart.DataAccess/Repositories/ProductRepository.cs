using ShoppingCart.DataAccess.Data;
using ShoppingCart.Models;
using System.Linq.Expressions;

namespace ShoppingCart.DataAccess.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public void Update(Product product)
        {
            var productDb = _context.products.FirstOrDefault(x => x.Id == product.Id);
            if (productDb != null)
            {
                productDb.Name = product.Name;
                productDb.Description = product.Description;
                productDb.Price = product.Price;
                if (product.ImageUrl != null)
                {
                    productDb.ImageUrl = product.ImageUrl;
                }
            }
        }

        public IEnumerable<Product> GetPagedProducts(string? searchTerm, int pageNumber, int pageSize, out int totalItems)
        {
            Expression<Func<Product, bool>>? filter = null;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filter = p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm)
                || p.Category.Name.Contains(searchTerm);
            }

            return GetPaged(
                filter: filter,
                orderBy: q => q.OrderBy(p => p.Id),
                includeProperties: "Category",
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalItems: out totalItems
            );
        }

    }
}
