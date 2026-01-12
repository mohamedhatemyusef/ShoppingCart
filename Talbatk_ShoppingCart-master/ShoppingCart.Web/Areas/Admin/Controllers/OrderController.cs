using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;
using ShoppingCart.Models;
using ShoppingCart.Utility;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;

namespace ShoppingCart.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderController : Controller
    {
        private IUnitOfWork _unitOfWork;
        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult AllOrders(string status)
        {
            IEnumerable<OrderHeader> orderHeader;

            if (User.IsInRole("Admin") || User.IsInRole("Employee"))
            {
                orderHeader = _unitOfWork.OrderHeaderRepository.GetAll(includeProperties: "ApplicationUser");
            }
            else
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                orderHeader = _unitOfWork.OrderHeaderRepository.GetAll(x => x.ApplicationUserId == claims.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                status = status.ToLower();

                switch (status)
                {
                    case "pending":
                        orderHeader = orderHeader.Where(x => x.PaymentStatus == PaymentStatus.StatusPending);
                        break;

                    case "approved":
                        orderHeader = orderHeader.Where(x => x.PaymentStatus == PaymentStatus.StatusAprroved);
                        break;

                    case "inprocess":
                        orderHeader = orderHeader.Where(x => x.OrderStatus == OrderStatus.StatusInProcess);
                        break;

                    case "shipped":
                        orderHeader = orderHeader.Where(x => x.OrderStatus == OrderStatus.StatusShipped);
                        break;

                    default:
                        break;
                }
            }

            return Json(new { data = orderHeader });
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            OrderVM orderVm = new OrderVM()
            {
                OrderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == id, includeProperties: "ApplicationUser"),
                OrderDetail = _unitOfWork.OrderDetailRepository.GetAll(x => x.OrderHeaderId == id, includeProperties: "Product")
            };

            return View(orderVm);
        }
        [Authorize(Roles = "Admin" + "," + "Employee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Details(OrderVM orderVM)
        {
            if (orderVM == null || orderVM.OrderHeader == null)
                return BadRequest();

            // Fetch the order from DB to ensure we update the correct record
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == orderVM.OrderHeader.Id);

            if (orderHeader == null)
                return NotFound();

            orderHeader.Name = orderVM.OrderHeader.Name;
            orderHeader.Phone = orderVM.OrderHeader.Phone;
            orderHeader.Address = orderVM.OrderHeader.Address;
            orderHeader.City = orderVM.OrderHeader.City;
            orderHeader.State = orderVM.OrderHeader.State;
            orderHeader.PostalCode = orderVM.OrderHeader.PostalCode;

            if (orderVM.OrderHeader.Carrier != null)
                orderHeader.Carrier = orderVM.OrderHeader.Carrier;
            if (orderVM.OrderHeader.TrackingNumber != null)
                orderHeader.TrackingNumber = orderVM.OrderHeader.TrackingNumber;


            if (!string.IsNullOrEmpty(orderVM.OrderHeader.OrderStatus))
                orderHeader.OrderStatus = orderVM.OrderHeader.OrderStatus;

            if (!string.IsNullOrEmpty(orderVM.OrderHeader.PaymentStatus))
                orderHeader.PaymentStatus = orderVM.OrderHeader.PaymentStatus;

            _unitOfWork.OrderHeaderRepository.Update(orderHeader);
            _unitOfWork.Save();

            TempData["success"] = "Order details updated successfully!";

            return RedirectToAction(nameof(Details), new { id = orderVM.OrderHeader.Id });
        }

        [HttpPost]
        [Authorize(Roles = "Admin" + "," + "Employee")]
        [ValidateAntiForgeryToken]
        public IActionResult InProcess(OrderVM vM)
        {
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == vM.OrderHeader.Id);

            if (orderHeader == null)
                return NotFound();

            _unitOfWork.OrderHeaderRepository.UpdateStatus(vM.OrderHeader.Id, OrderStatus.StatusInProcess, null);
            _unitOfWork.Save();

            TempData["success"] = "Order status updated to In Process.";
            return RedirectToAction(nameof(Details), new { id = orderHeader.Id });
        }


        [HttpPost]
        [Authorize(Roles = "Admin" + "," + "Employee")]
        [ValidateAntiForgeryToken]
        public IActionResult ShipOrder(OrderVM vM)
        {
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == vM.OrderHeader.Id);

            if (orderHeader == null)
                return NotFound();
            orderHeader.Carrier = vM.OrderHeader.Carrier;
            orderHeader.TrackingNumber = vM.OrderHeader.TrackingNumber;
            orderHeader.OrderStatus = OrderStatus.StatusShipped;
            orderHeader.DateOfShipping = DateTime.Now;

            if (string.IsNullOrWhiteSpace(orderHeader.TrackingNumber) || string.IsNullOrWhiteSpace(orderHeader.Carrier))
            {
                TempData["error"] = "Tracking number and carrier must be provided before shipping.";
                return RedirectToAction(nameof(Details), new { id = orderHeader.Id });
            }

            _unitOfWork.OrderHeaderRepository.Update(orderHeader);
            _unitOfWork.Save();

            TempData["success"] = "Order marked as shipped successfully!";
            return RedirectToAction(nameof(Details), new { id = orderHeader.Id });
        }

        [HttpPost]
        [Authorize(Roles = "Admin" + "," + "Employee")]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(OrderVM Vm)
        {
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(x => x.Id == Vm.OrderHeader.Id);

            if (orderHeader == null)
                return NotFound();

            if (orderHeader.PaymentStatus == PaymentStatus.StatusAprroved)
            {
                var refund = new RefundCreateOptions
                {
                    Reason = RefundReasons.RequestedByCustomer,
                    PaymentIntent = orderHeader.PaymentIntentId,
                };
                var service = new RefundService();
                Refund Refund = service.Create(refund);
                _unitOfWork.OrderHeaderRepository.UpdateStatus(orderHeader.Id, OrderStatus.StatusCancelled);
            }
            else
            {
                _unitOfWork.OrderHeaderRepository.UpdateStatus(orderHeader.Id, OrderStatus.StatusCancelled);
            }

            _unitOfWork.Save();
            TempData["success"] = "Order has been cancelled successfully.";
            return RedirectToAction(nameof(Details), new { id = orderHeader.Id });
        }



        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public IActionResult PayNow(OrderVM vM)
        {
            var orderHeader = _unitOfWork.OrderHeaderRepository.GetT(
                x => x.Id == vM.OrderHeader.Id,
                includeProperties: "ApplicationUser"
            );

            if (orderHeader == null)
                return NotFound();

            var orderDetails = _unitOfWork.OrderDetailRepository.GetAll(
                x => x.OrderHeaderId == vM.OrderHeader.Id,
                includeProperties: "Product"
            );

            var domain = "https://localhost:44338/";
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = domain + $"Customer/Cart/OrderSuccess?id={vM.OrderHeader.Id}",
                CancelUrl = domain + $"Customer/Cart/OrderFailed"
            };

            foreach (var item in orderDetails)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100),
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Name
                        }
                    },
                    Quantity = item.count
                });
            }

            var service = new SessionService();
            Session session = service.Create(options);

            _unitOfWork.OrderHeaderRepository.PaymentStatus(vM.OrderHeader.Id, session.Id, session.PaymentIntentId);
            _unitOfWork.Save();

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }

    }
}
