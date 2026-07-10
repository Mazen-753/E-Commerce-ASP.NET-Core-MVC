using DataAccess.Repository.IRepository;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace E_Commerce.Controllers
{
    public class MyAccountController : Controller
    {
        private readonly IOrderItemRepository orderItemRepository;
        private readonly IOrderRepository orderRepository;
        private readonly IReviewRepository reviewRepository;
        private readonly IProductRepository productRepository;
        private readonly IDiscountRepository discountRepository;
        private readonly UserManager<ApplicationUser> userManager;

        public MyAccountController(IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IReviewRepository reviewRepository,
           IProductRepository productRepository,
           IDiscountRepository discountRepository,
           UserManager<ApplicationUser> userManager)
        {
            this.orderItemRepository = orderItemRepository;
            this.orderRepository = orderRepository;
            this.reviewRepository = reviewRepository;
            this.productRepository = productRepository;
            this.discountRepository = discountRepository;
            this.userManager = userManager;
        }
        public IActionResult Index()
        {
            var userId = userManager.GetUserId(User);
            var orders = orderRepository.GetAll([
                e=> e.OrderItems,
                e => e.User,
                e => e.Payment,
                e => e.Discount
                ], expression: e => e.UserId == userId);
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var userId = userManager.GetUserId(User);
            var order = orderRepository.GetOne([
                e=> e.OrderItems,
                e => e.User,
                e => e.Payment,
                e => e.Discount
            ], expression: o => o.Id == id && o.UserId == userId);
            if (order == null) return RedirectToAction("NotFoundPage", "Home");
            return View(order);
        }

        public IActionResult MyReviews()
        {
            var userId = userManager.GetUserId(User);
            var reviews = reviewRepository.GetAll([e => e.Product], expression: e => e.UserId == userId);
            return View(reviews);
        }

        public IActionResult Delete(int id)
        {
            Review review = new Review() { Id = id };
            reviewRepository.Delete(review);
            TempData["SuccessMessage"] = "Review Deleted Successfully!";
            return RedirectToAction("MyReviews");
        }

        public IActionResult BestSeller()
        {
            var products = productRepository.GetAll();
            var BestSeller = products.OrderByDescending(p => p.SalesCount)
                .Where(p => p.SalesCount >= 2)
                .Take(5).ToList();
            foreach(var item in BestSeller)
            {
                item.IsBestSeller = true;
            }
            return View(BestSeller);
        }

        public IActionResult AvailableCouponCode()
        {
            var coupons = discountRepository.GetAll(expression: e => e.StartDate < DateTime.Now &&
            e.EndDate > DateTime.Now && e.CouponCounter != 0);
            return View(coupons);
        }
    }
}
