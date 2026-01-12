using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
    }
}
