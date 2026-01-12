using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        public int DisplayOrder { get; set; }
        [ValidateNever]
        public string ImageUrl { get; set; }
        public DateTime CreateDateTime { get; set; }
        public IEnumerable<Department>? Departments { get; set; }
    }
}
