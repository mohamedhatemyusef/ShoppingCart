using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface ICartRepository : IRepository<Cart>
    {
        void IncrementCartItem(Cart cartItem, int count);
    }
}
