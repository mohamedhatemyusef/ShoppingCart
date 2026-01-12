using ShoppingCart.DataAccess.Data;
using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        private ApplicationDbContext _context;
        public CartRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public void IncrementCartItem(Cart cartItem, int count)
        {
            if (cartItem == null)
                throw new ArgumentNullException(nameof(cartItem));

            cartItem.Count += count;

            _context.Carts.Update(cartItem);
        }
    }
}
