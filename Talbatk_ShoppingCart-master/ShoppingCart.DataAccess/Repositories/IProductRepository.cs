using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        void Update(Product product);
        IEnumerable<Product> GetPagedProducts(string? searchTerm, int pageNumber, int pageSize, out int totalItems);
    }
}
