using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;
using ShoppingCart.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace ShoppingCart.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var categories = _unitOfWork.CategoryRepository.GetAll().Take(4).ToList();
            var products = _unitOfWork.ProductRepository.GetAll(includeProperties: "Category")
                               .Take(8).ToList();

            var vm = new HomeVM
            {
                Categories = categories,
                Products = products
            };

            return View(vm);
        }
        [HttpGet]
        public IActionResult GetAllPRoducts(string? searchTerm, int pageNumber = 1, int pageSize = 12)
        {
            var products = _unitOfWork.ProductRepository.GetPagedProducts(searchTerm, pageNumber, pageSize, out int totalItems);
            var viewModel = new ProductVM
            {
                Products = products,
                SearchTerm = searchTerm,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return View(viewModel);
        }

        [HttpGet("GetProductsByCategory")]
        public IActionResult ProductsByCategory(int categoryId)
        {
            var category = _unitOfWork.CategoryRepository.GetT(c => c.Id == categoryId);
            if (category == null)
            {
                return NotFound();
            }

            var products = _unitOfWork.ProductRepository
                                      .GetAll(includeProperties: "Category")
                                      .Where(p => p.CategoryId == categoryId)
                                      .ToList();

            ViewBag.CategoryName = category.Name;

            return View(products);
        }
        [HttpGet]
        public IActionResult Details(int? productId)
        {
            if (productId == null || productId == 0)
            {
                return NotFound();
            }

            var product = _unitOfWork.ProductRepository.GetT(
                x => x.Id == productId,
                includeProperties: "Category"
            );

            if (product == null)
            {
                return NotFound();
            }

            Cart cartVM = new Cart
            {
                Product = product,
                Count = 1,
                ProductId = product.Id
            };

            return View(cartVM);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Details(Cart cart)
        {
            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (userId == null)
                {
                    return Unauthorized();
                }

                cart.ApplicationUserId = userId;

                var cartItem = _unitOfWork.CartRepository.GetT(
                    x => x.ProductId == cart.ProductId && x.ApplicationUserId == userId
                );

                if (cartItem == null)
                {
                    _unitOfWork.CartRepository.Add(cart);
                }
                else
                {
                    _unitOfWork.CartRepository.IncrementCartItem(cartItem, cart.Count);
                }

                _unitOfWork.Save();
                return RedirectToAction("Index", "Cart");
            }

            cart.Product = _unitOfWork.ProductRepository.GetT(x => x.Id == cart.ProductId, includeProperties: "Category");
            return View(cart);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
