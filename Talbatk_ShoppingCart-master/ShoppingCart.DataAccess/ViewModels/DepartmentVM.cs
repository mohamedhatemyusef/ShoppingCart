using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShoppingCart.Models;

namespace ShoppingCart.DataAccess.ViewModels
{
    public class DepartmentVM
    {
        public Department Department { get; set; } = new Department();
        public IEnumerable<Department> departments { get; set; } = new List<Department>();
        [ValidateNever]
        public IEnumerable<SelectListItem> Categories { get; set; }
    }
}
