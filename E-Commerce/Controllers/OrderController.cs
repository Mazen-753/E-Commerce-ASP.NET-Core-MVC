using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models;
using Utility;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]

    public class OrderController : Controller
    {
        private readonly IOrderRepository orderRepository;
        private readonly IOrderItemRepository orderItemRepository;
        private readonly ICartRepository cartRepository;
        private readonly UserManager<ApplicationUser> userManager;

        public OrderController(IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            ICartRepository cartRepository,
            UserManager<ApplicationUser> userManager)
        {
            this.orderRepository = orderRepository;
            this.orderItemRepository = orderItemRepository;
            this.cartRepository = cartRepository;
            this.userManager = userManager;
        }

        public IActionResult Index(string? searchTerm, string status, int page = 1, int pageSize = 6)
        {
            var orders = orderRepository.GetAll([o => o.OrderItems, o => o.Discount, o => o.Payment, o => o.User]);
            if (!string.IsNullOrEmpty(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
            {
                if (Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
                {
                    orders = orders.Where(o => o.Status == parsedStatus).ToList();
                }
                else
                {
                    TempData["ErrorMessage"] = "Invalied order Status.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                orders = orders.Where(o =>
                o.Id.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(o.User?.FullName) && o.User.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
            }
            var totalOrders = orders.Count();
            var totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);
            var orderPaged = orders.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.SelectedStatus = status;
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;

            return View(orderPaged);
        }

        public IActionResult Details(int id)
        {
            var order = orderRepository.GetOne([o => o.OrderItems, o => o.Payment, o => o.Discount, o=> o.User],
                expression: e => e.Id == id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found";
                return RedirectToAction("NotFoundPage", "Home");
            }
            ViewBag.OrderItem = orderItemRepository.GetAll([e => e.Product], expression: e => e.OrderId == id);
            return View(order);
        }

        [HttpGet]
        public IActionResult Create ()
        {
            Order order = new Order()
            {
                UserId = userManager.GetUserId(User)
            };
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {
                orderRepository.Add(order);
                ViewData["SuccessMessage"] = "Order Created Successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "There was an error when creating order!";
            return View(order);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var order = orderRepository.GetOne([e => e.Payment], expression: e => e.Id == id);
            if(order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("NotFoundPage", "Home");
            }
            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                orderRepository.Update(order);
                TempData["SuccessMessage"] = "Order Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessgae"] = "There was an error occured when updating order.";
            return View(order);
        }

        public IActionResult Delete(int id)
        {
            Order order = new Order()
            {
                Id = id
            };
            if(order == null)
            {
                TempData["ErrorMessgae"] = "Order not found";
                return RedirectToAction("NotFoundPage", "Home");
            }
            orderRepository.Delete(order);
            TempData["SuccessMessage"] = "Order Deleted Successfully!";
            return RedirectToAction("Index");
        }


    }
}
