using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Utility;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]
    public class OrderItemController : Controller
    {
        private readonly IOrderItemRepository orderItemRepository;
        private readonly IOrderRepository orderRepository;
        private readonly IProductRepository productRepository;

        public OrderItemController(IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IProductRepository productRepository)
        {
            this.orderItemRepository = orderItemRepository;
            this.orderRepository = orderRepository;
            this.productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var orderItems = orderItemRepository.GetAll([e => e.Order, e => e.Order.User, e => e.Product]);
            return View(orderItems);
        }

        public IActionResult Details(int id)
        {
            var orderItems = orderItemRepository.GetAll(expression: e => e.OrderId == id);
            if (orderItems == null) return RedirectToAction("NotFoundPage", "Home");
            return View(orderItems);
        }

        [HttpGet]
        public IActionResult Create()
        {
            OrderItem orderItem = new OrderItem();
            ViewBag.Product = productRepository.GetAll();
            ViewBag.Orders = orderRepository.GetAll();
            return View(orderItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cretate(OrderItem orderItem)
        {
            if (ModelState.IsValid)
            {
                orderItemRepository.Add(orderItem);
                TempData["SuccessMessage"] = "Order Item Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Product = productRepository.GetAll();
            ViewBag.Orders = orderRepository.GetAll([o=> o.User]);
            return View(orderItem);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var orderItem = orderItemRepository.GetOne([o => o.Product, o => o.Order], o => o.Id == id);
            if (orderItem == null) return RedirectToAction("NotFoundPage", "Home");
            ViewBag.Product = productRepository.GetAll();
            ViewBag.Orders = orderRepository.GetAll([o => o.User]);
            return View(orderItem);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(OrderItem orderItem)
        {
            if (ModelState.IsValid)
            {
                orderItemRepository.Update(orderItem);
                TempData["SuccessMessage"] = "Order Item is Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Product = productRepository.GetAll();
            ViewBag.Orders = orderRepository.GetAll([o => o.User]);
            return View(orderItem);

        }

        public IActionResult Delete(int id)
        {
            OrderItem orderItem = new OrderItem { Id = id };
            orderItemRepository.Delete(orderItem);
            return RedirectToAction("Index", "Order");
        }
    }
}
