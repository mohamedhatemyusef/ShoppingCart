using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;
using ShoppingCart.Models;
using ShoppingCart.Utility;
using Stripe.Checkout;
using System.Security.Claims;
using Session = Stripe.Checkout.Session;
using SessionCreateOptions = Stripe.Checkout.SessionCreateOptions;
using SessionService = Stripe.Checkout.SessionService;

namespace ShoppingCart.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private IUnitOfWork _unitOfWork;
        public CartVM cartVM { get; set; }
        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            int cartCount = 0;
            if (claims != null)
            {
                cartCount = _unitOfWork.CartRepository.GetAll(c => c.ApplicationUserId == claims.Value).Count();
            }

            ViewData["CartCount"] = cartCount;

            var cartItems = _unitOfWork.CartRepository.GetAll(
                x => x.ApplicationUserId == claims.Value,
                includeProperties: "Product"
            );

            var cartVM = new CartVM()
            {
                ListOfCart = cartItems,
                OrderHeader = new OrderHeader()
            };

            foreach (var item in cartVM.ListOfCart)
            {
                cartVM.OrderHeader.OrderTotal += (item.Product.Price * item.Count);
            }

            return View(cartVM);
        }

        [HttpPost]
        public IActionResult Increment(int cartId)
        {
            var cartItem = _unitOfWork.CartRepository.GetT(c => c.Id == cartId);
            if (cartItem != null)
            {
                cartItem.Count += 1;
                _unitOfWork.Save();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Decrement(int cartId)
        {
            var cartItem = _unitOfWork.CartRepository.GetT(c => c.Id == cartId);
            if (cartItem != null)
            {
                if (cartItem.Count > 1)
                {
                    cartItem.Count -= 1;
                }
                else
                {
                    _unitOfWork.CartRepository.Delete(cartItem);
                }
                _unitOfWork.Save();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int cartId)
        {
            var cartItem = _unitOfWork.CartRepository.GetT(c => c.Id == cartId);
            if (cartItem != null)
            {
                _unitOfWork.CartRepository.Delete(cartItem);
                _unitOfWork.Save();
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Summary()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            cartVM = new CartVM()
            {
                ListOfCart = _unitOfWork.CartRepository.GetAll
                (x => x.ApplicationUserId == claims.Value, includeProperties: "Product"),
                OrderHeader = new OrderHeader()
            };
            cartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser.GetT(x => x.Id == claims.Value);
            cartVM.OrderHeader.Name = cartVM.OrderHeader.ApplicationUser.Name;
            cartVM.OrderHeader.Phone = cartVM.OrderHeader.ApplicationUser.PhoneNumber;
            cartVM.OrderHeader.Address = cartVM.OrderHeader.ApplicationUser.Address;
            cartVM.OrderHeader.City = cartVM.OrderHeader.ApplicationUser.City;
            cartVM.OrderHeader.State = cartVM.OrderHeader.ApplicationUser.State;
            cartVM.OrderHeader.PostalCode = cartVM.OrderHeader.ApplicationUser.PinCode;

            foreach (var item in cartVM.ListOfCart)
            {
                cartVM.OrderHeader.OrderTotal += (item.Product.Price * item.Count);
            }

            return View(cartVM);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Summary(CartVM cartVM)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            cartVM.ListOfCart = _unitOfWork.CartRepository.GetAll(
                x => x.ApplicationUserId == claims.Value,
                includeProperties: "Product"
            );

            cartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser.GetT(x => x.Id == claims.Value);

            if (cartVM.OrderHeader.ApplicationUser != null)
            {
                cartVM.OrderHeader.Name = cartVM.OrderHeader.ApplicationUser.Name;
                cartVM.OrderHeader.Phone = cartVM.OrderHeader.ApplicationUser.PhoneNumber;
                cartVM.OrderHeader.Address = cartVM.OrderHeader.ApplicationUser.Address;
                cartVM.OrderHeader.City = cartVM.OrderHeader.ApplicationUser.City;
                cartVM.OrderHeader.State = cartVM.OrderHeader.ApplicationUser.State;
                cartVM.OrderHeader.PostalCode = cartVM.OrderHeader.ApplicationUser.PinCode;

                cartVM.OrderHeader.DateOfOrder = DateTime.Now;
                cartVM.OrderHeader.PaymentStatus = PaymentStatus.StatusPending;
                cartVM.OrderHeader.OrderStatus = OrderStatus.StatusPending;
            }
            else
            {
                ModelState.AddModelError("", "User information not found.");
                return View(cartVM);
            }

            foreach (var item in cartVM.ListOfCart)
            {
                cartVM.OrderHeader.OrderTotal += (item.Product.Price * item.Count);
            }

            _unitOfWork.OrderHeaderRepository.Add(cartVM.OrderHeader);
            _unitOfWork.Save();

            foreach (var item in cartVM.ListOfCart)
            {
                var orderDetail = new OrderDetail
                {
                    OrderHeaderId = cartVM.OrderHeader.Id,
                    ProductId = item.ProductId,
                    count = item.Count,
                    Price = item.Product.Price
                };
                _unitOfWork.OrderDetailRepository.Add(orderDetail);
            }
            _unitOfWork.Save();

            var domain = "https://localhost:44338/";
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = domain + $"Customer/Cart/OrderSuccess?id={cartVM.OrderHeader.Id}",
                CancelUrl = domain + $"Customer/Cart/OrderFailed"
            };

            foreach (var item in cartVM.ListOfCart)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Product.Price * 100),
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Name,
                        },
                    },
                    Quantity = item.Count,
                });
            }

            var service = new SessionService();
            Session session = service.Create(options);

            _unitOfWork.OrderHeaderRepository.PaymentStatus(
                cartVM.OrderHeader.Id,
                session.Id,
                null
            );
            _unitOfWork.Save();

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }


        [HttpGet]
        public IActionResult OrderSuccess(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(
                x => x.Id == id,
                includeProperties: "ApplicationUser"
            );

            if (orderHeader == null)
            {
                return NotFound("Order not found.");
            }

            if (orderHeader.ApplicationUserId != claims.Value)
            {
                return Unauthorized();
            }

            if (!string.IsNullOrEmpty(orderHeader.SessionId))
            {
                try
                {
                    var service = new SessionService();
                    Session session = service.Get(orderHeader.SessionId);

                    if (session != null && session.PaymentStatus?.ToLowerInvariant() == "paid")
                    {
                        orderHeader.PaymentIntentId = session.PaymentIntentId;

                        _unitOfWork.OrderHeaderRepository.UpdateStatus(
                            id,
                            OrderStatus.StatusAprroved,
                            PaymentStatus.StatusAprroved
                        );

                        _unitOfWork.Save();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Stripe error: {ex.Message}");
                }
            }

            return View(orderHeader);
        }

        [HttpGet]
        public IActionResult OrderFailed(int id)
        {
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == id,
                includeProperties: "ApplicationUser");

            if (orderHeader != null)
            {
                _unitOfWork.OrderHeaderRepository.UpdateStatus(id, OrderStatus.StatusCancelled,
                    PaymentStatus.StatusRejected);
                _unitOfWork.Save();
            }

            return View(orderHeader);
        }


    }
}
