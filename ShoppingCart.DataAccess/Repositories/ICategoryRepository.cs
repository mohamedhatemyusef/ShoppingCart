using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        void Update(Category category);
        IEnumerable<Category> GetPagedCategories(string? searchTerm, int pageNumber, int pageSize, out int totalItems);
    }
}
