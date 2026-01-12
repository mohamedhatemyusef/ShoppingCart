using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader>
    {
        void Update(OrderHeader orderHeader);
        void UpdateStatus(int Id, string orderStatus, string? paymentStatus = null);
        void PaymentStatus(int Id, string sessionId, string paymentIntentId);
    }
}
