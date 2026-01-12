using Microsoft.AspNetCore.Mvc;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;

namespace ShoppingCart.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private IUnitOfWork _unitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        public CategoryController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index(string? searchTerm, int pageNumber = 1, int pageSize = 5)
        {
            var categories = _unitOfWork.CategoryRepository.GetPagedCategories(searchTerm, pageNumber, pageSize, out int totalItems);
            var viewModel = new CategoryVM
            {
                Categories = categories,
                SearchTerm = searchTerm,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return View(viewModel);
        }
        [HttpGet]
        public IActionResult CreateUpdate(int? id)
        {
            CategoryVM categoryVM = new CategoryVM();
            if (id == null || id == 0)
            {
                return View(categoryVM);
            }
            else
            {
                categoryVM.Category = _unitOfWork.CategoryRepository.GetT(x => x.Id == id);
                if (categoryVM.Category == null)
                {
                    return NotFound();
                }
                else
                {
                    return View(categoryVM);
                }
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUpdate(CategoryVM categoryVM, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;
                if (file != null)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "CategoryImage");
                    fileName = Guid.NewGuid().ToString() + "-" + file.FileName;
                    string filePath = Path.Combine(uploadDir, fileName);
                    if (categoryVM.Category.ImageUrl != null)
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                            categoryVM.Category.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    categoryVM.Category.ImageUrl = @"\CategoryImage\" + fileName;
                }
                if (categoryVM.Category.Id == 0)
                {
                    _unitOfWork.CategoryRepository.Add(categoryVM.Category);
                    TempData["Success"] = "Category Created Successfully!";
                }
                else
                {
                    _unitOfWork.CategoryRepository.Update(categoryVM.Category);
                    TempData["Success"] = "Category Updated Successfully!";
                }
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var category = _unitOfWork.CategoryRepository.
                GetT(x => x.Id == id, includeProperties: "Departments");
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                return View(category);
            }
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var category = _unitOfWork.CategoryRepository
                .GetT(x => x.Id == id, includeProperties: "Departments");

            if (category == null)
            {
                return NotFound();
            }

            // 🔹 Optional: delete image from wwwroot
            if (!string.IsNullOrEmpty(category.ImageUrl))
            {
                var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, category.ImageUrl.TrimStart('\\'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // 🔹 Optional: delete departments that belong to this category
            if (category.Departments != null && category.Departments.Any())
            {
                _unitOfWork.DepartmentRepository.DeleteRange(category.Departments);
            }

            _unitOfWork.CategoryRepository.Delete(category);
            _unitOfWork.Save();

            TempData["Success"] = "Category deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
