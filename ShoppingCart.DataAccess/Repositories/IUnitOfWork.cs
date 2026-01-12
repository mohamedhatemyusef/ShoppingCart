namespace ShoppingCart.DataAccess.Repositories
{
    public interface IUnitOfWork
    {
        ICategoryRepository CategoryRepository { get; }
        IProductRepository ProductRepository { get; }
        ICartRepository CartRepository { get; }
        IOrderHeaderRepository OrderHeaderRepository { get; }
        IOrderDetailRepository OrderDetailRepository { get; }
        IDepartmentRepository DepartmentRepository { get; }
        IApplicationUserRepository ApplicationUser { get; }
        void Save();
    }
}
