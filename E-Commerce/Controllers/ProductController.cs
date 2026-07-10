using DataAccess.Repository;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;
using System.Globalization;
using Utility;

namespace E_Commerce.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository productRepository;
        private readonly IReviewRepository reviewRepository;
        private readonly IOrderRepository orderRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly UserManager<ApplicationUser> userManager;

        public ProductController(
            IProductRepository productRepository, 
            IReviewRepository reviewRepository,
            UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository,
            ICategoryRepository categoryRepository,
            IPaymentRepository paymentRepository)
        {
            this.productRepository = productRepository;
            this.reviewRepository = reviewRepository;
            this.userManager = userManager;
            this.orderRepository = orderRepository;
            this.categoryRepository = categoryRepository;
            this.paymentRepository = paymentRepository;
        }
        public IActionResult Index(int page =1, int pageSize = 6)
        {
            var products = productRepository.GetAll()
                .OrderBy(p => p.CategoryId)
                .ThenByDescending(p => p.SalesCount)
                .ToList();

            var BestSeller = products
                .OrderByDescending(p => p.SalesCount)
                .Where(p => p.SalesCount >= 2)
                .Take(5)
                .ToList();
            foreach (var item in BestSeller)
            {
                item.IsBestSeller = true;
            }

            var totalProduct = products.Count();
            var totalPages = (int)Math.Ceiling((double)(totalProduct) / pageSize);

            var productPaged = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            return View(productPaged);
        }

        public IActionResult Details(int id)
        {
            var product = productRepository.GetOne([e => e.Category], e => e.Id == id);
            ViewBag.reviews = reviewRepository.GetAll([e => e.User], expression : e => e.ProductId == id);
            string userId = userManager.GetUserId(User);
            ViewBag.UserId = userId;
            
            if(product == null)
            {
                TempData["ErrorMessage"] = "Product Not Found.";
                return RedirectToAction("NotFoundPage", "Home");
            }

            bool hasPurchased = false;
            if (!string.IsNullOrEmpty(userId)) {
                hasPurchased = orderRepository.GetAll([e => e.OrderItems])
                    .Any(o => o.UserId == userId && o.OrderItems
                    .Any(oi => oi.ProductId == id));
            }
            ViewBag.HasPurchased = hasPurchased;
            ViewBag.Stock = product.Stock;
            return View(product);
            //string user
        }

        [Authorize(Roles = SD.Admin)]
        public IActionResult Search(String query)
        {
            var products = productRepository.GetAll([e => e.Category],
                e => e.Name.Contains(query) || e.Description.Contains(query) || e.Category.Name.Contains(query));
            return View(products);
        }

        [HttpGet]
        [Authorize(Roles = SD.Admin)]
        public IActionResult Create()
        {
            Product product = new Product();
            var categories = categoryRepository.GetAll().Select(e => 
                new SelectListItem { Text = e.Name, Value = e.Id.ToString() });
            ViewBag.Categories = categories;
            return View(product); 
        }

        [HttpPost]
        [Authorize(Roles = SD.Admin)]
        public IActionResult Create(Product product, IFormFile imageUrl)
        {
            if (ModelState.IsValid)
            {
                if(imageUrl.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageUrl.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        imageUrl.CopyTo(stream);
                    }
                    product.ImageUrl = fileName;
                }
                productRepository.Add(product);
                TempData["SuccessMessage"] = "Product Created Successfully!";
                return RedirectToAction("Index");
            }
            var categories = categoryRepository.GetAll().Select(e =>
                new SelectListItem { Text = e.Name, Value = e.Id.ToString() });
            ViewBag.Categories = categories;
            TempData["ErrorMessage"] = "Failed To Create Product, Please Try again.";
            return View(product);
        }

        [HttpGet]
        [Authorize(Roles = SD.Admin)]
        public IActionResult Edit(int id)
        {
            var product = productRepository.GetOne(expression: e => e.Id == id);
            if(product == null)
            {
                TempData["ErrorMessage"] = "Product Not Found";
                return RedirectToAction("NotFoundPage", "Home");
            }
            var categories = categoryRepository.GetAll();
            ViewBag.Categories = categories;
            return View(product);
        }

        [HttpPost]
        [Authorize(Roles = SD.Admin)]
        public IActionResult Edit(Product product, IFormFile imageUrl)
        {
            ModelState.Remove("ImageUrl");
            var oldProduct = productRepository.GetOne([], e => e.Id == product.Id, false);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product Not Found";
                return RedirectToAction("NotFoundPage", "Home");
            }
            if (ModelState.IsValid)
            {
                if(imageUrl != null && imageUrl.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageUrl.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", oldProduct.ImageUrl);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        imageUrl.CopyTo(stream);
                    }
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                    product.ImageUrl = fileName;
                }
                else
                {
                    product.ImageUrl = oldProduct.ImageUrl;
                }
                productRepository.Update(product);
                TempData["SuccessMessage"] = "Proeduct Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            var categories = categoryRepository.GetAll().Select(e =>
                new SelectListItem { Text = e.Name, Value = e.Id.ToString() });
            ViewBag.Categories = categories;
            TempData["ErrorMessage"] = "Failed to update Product, Please try again.";
            return View(product);
        }

        [HttpGet]
        [Authorize(Roles = SD.Admin)]
        public IActionResult Delete(int id)
        {
            var product = productRepository.GetOne([], e => e.Id == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product Not Found";
                return RedirectToAction(nameof(Index));
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", product.ImageUrl);
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            productRepository.Delete(product);
            TempData["SuccessMessage"] = "Proeduct Deleted Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = SD.Admin)]
        public IActionResult Statistics()
        {
            var users = userManager.Users.ToList();
            var orders = orderRepository.GetAll();
            var newestOrders = orderRepository.GetAll(expression: e => e.Status == OrderStatus.Pending);
            var salesdData = orderRepository.GetAll().Where(s => s.OrderDate >= DateTime.Now.AddMonths(-6)
            && s.Status != OrderStatus.Canceled)
                .GroupBy(s => s.OrderDate.Month)
                .Select(g => new
                {
                    month = g.Key,
                    TotalSales = g.Sum(s => s.TotalAmount)
                }).OrderBy(s => s.month)
                .ToList();

            var payments = paymentRepository.GetAll(expression: e => e.Staues == paymentStaues.Success);
            var salesMonths = salesdData.Select(s =>
                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(s.month)).ToArray();
            var salesAmount = salesdData.Select(s => s.TotalSales).ToArray();

            ViewBag.TotalPayment = payments.Sum(p => p.Amount);
            ViewBag.SalesMonths = salesMonths;
            ViewBag.SalesAmount = salesAmount;
            ViewBag.TotalSales = orders.Where(p=> p.Status != OrderStatus.Canceled).Sum(p=>p.TotalAmount);
            ViewBag.TotalOrdersNo = newestOrders.Count();
            ViewBag.Users = users.Count();

            return View();
        }

        [Authorize(Roles = SD.Admin)]
        public IActionResult OutOfStockProduct()
        {
            var products = productRepository.GetAll(expression: e => e.Stock == 0);
            return View(products);
        }



    }
}
