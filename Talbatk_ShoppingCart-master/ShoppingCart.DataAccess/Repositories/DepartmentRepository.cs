using ShoppingCart.DataAccess.Data;
using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.Repositories
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        private ApplicationDbContext _context;
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public void Update(Department department)
        {
            var departmentDb = _context.Departments.FirstOrDefault(x => x.Id == department.Id);
            if (departmentDb != null)
            {
                departmentDb.Name = department.Name;
                departmentDb.ImageUrl = department.ImageUrl;
            }
        }
    }
}
