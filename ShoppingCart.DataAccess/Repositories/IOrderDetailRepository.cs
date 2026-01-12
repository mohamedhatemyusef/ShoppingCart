using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface IOrderDetailRepository : IRepository<OrderDetail>
    {
        void Update(OrderDetail orderDetail);
    }
}
