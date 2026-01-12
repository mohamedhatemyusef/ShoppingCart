using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;

namespace ShoppingCart.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private IUnitOfWork _unitOfWork;
        private IWebHostEnvironment _webHostEnvironment;
        public DepartmentController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        //GetAll Departments
        public IActionResult Index()
        {
            DepartmentVM departmentVM = new DepartmentVM();
            departmentVM.departments = _unitOfWork.DepartmentRepository.GetAll();
            return View(departmentVM);
        }
        //CreateUpdate Department
        [HttpGet]
        public IActionResult CreateUpdate(int? id)
        {
            DepartmentVM departmentVM = new DepartmentVM()
            {
                Department = new(),
                Categories = _unitOfWork.CategoryRepository.GetAll().Select(x =>
                new SelectListItem()
                {
                    Text = x.Name,
                    Value = x.Id.ToString(),
                }),
            };
            if (id == null || id == 0)
            {
                return View(departmentVM);
            }
            else
            {
                departmentVM.Department = _unitOfWork.DepartmentRepository.GetT(x => x.Id == id);
                if (departmentVM.Department == null)
                {
                    return NotFound();
                }
                else
                {
                    return View(departmentVM);
                }
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUpdate(DepartmentVM departmentVM, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;

                if (file != null)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "DepartmentImage");
                    fileName = Guid.NewGuid().ToString() + "-" + file.FileName;
                    string filePath = Path.Combine(uploadDir, fileName);

                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(departmentVM.Department.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                            departmentVM.Department.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    departmentVM.Department.ImageUrl = @"\DepartmentImage\" + fileName;
                }

                if (departmentVM.Department.Id == 0)
                {
                    departmentVM.Department.CreateDateTime = DateTime.Now;
                    _unitOfWork.DepartmentRepository.Add(departmentVM.Department);
                    TempData["Success"] = "Department Created Successfully!";
                }
                else
                {
                    _unitOfWork.DepartmentRepository.Update(departmentVM.Department);
                    TempData["Success"] = "Department Updated Successfully!";
                }

                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            // 🔹 Reload categories when validation fails
            departmentVM.Categories = _unitOfWork.CategoryRepository.GetAll()
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                });

            return View(departmentVM);
        }


        //Delete Department
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var department = _unitOfWork.DepartmentRepository.GetT(x => x.Id == id);
            if (department == null)
            {
                return NotFound();
            }
            else
            {
                return View(department);
            }
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteData(int? id)
        {
            var department = _unitOfWork.DepartmentRepository.GetT(x => x.Id == id);
            if (department == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(department.ImageUrl))
            {
                var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, department.ImageUrl.TrimStart('\\'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }
            _unitOfWork.DepartmentRepository.Delete(department);
            _unitOfWork.Save();
            TempData["Success"] = "Department Deleted Successfully!";
            return RedirectToAction("Index");
        }
    }
}
