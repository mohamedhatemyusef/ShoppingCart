using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        void Update(Department department);
    }
}
