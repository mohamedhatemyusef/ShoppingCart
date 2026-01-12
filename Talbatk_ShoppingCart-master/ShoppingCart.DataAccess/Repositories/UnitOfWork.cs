using ShoppingCart.DataAccess.Data;

namespace ShoppingCart.DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _context;

        public ICategoryRepository CategoryRepository { get; private set; }
        public IDepartmentRepository DepartmentRepository { get; private set; }
        public IProductRepository ProductRepository { get; private set; }
        public ICartRepository CartRepository { get; private set; }
        public IOrderHeaderRepository OrderHeaderRepository { get; private set; }
        public IOrderDetailRepository OrderDetailRepository { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            CategoryRepository = new CategoryRepository(context);
            DepartmentRepository = new DepartmentRepository(context);
            ProductRepository = new ProductRepository(context);
            CartRepository = new CartRepository(context);
            OrderHeaderRepository = new OrderHeaderRepository(context);
            OrderDetailRepository = new OrderDetailRepository(context);
            ApplicationUser = new ApplicationUserRepository(context);
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
