using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using System.Globalization;

namespace E_Commerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> logger;
        private readonly IProductRepository productRepository;

        public HomeController(ILogger<HomeController> logger,IProductRepository productRepository)
        {
            this.logger = logger;
            this.productRepository = productRepository;
        }

        public IActionResult Index(int page = 1, int pageSize = 6)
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

            foreach(var item in BestSeller)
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

        public IActionResult Search(string query, double? minPrice, double? maxPrice, int? minRate, int? maxRate)
        {
            var products = productRepository.GetAll([
                e=> e.Category], expression: e =>
                (string.IsNullOrEmpty(query) || e.Name.Contains(query) || e.Description.Contains(query) || e.Category.Name.Contains(query)) &&
                (!minPrice.HasValue || e.Price >= minPrice.Value) &&
                (!maxPrice.HasValue || e.Price <= maxPrice.Value) &&
                (!minRate.HasValue || e.Price >= minRate.Value) &&
                (!maxRate.HasValue || e.Price <= maxRate.Value));

            ViewData["SearchQuery"] = query;
            ViewData["MinPrice"] = minPrice;
            ViewData["MaxPrice"] = maxPrice;
            ViewData["MinRate"] = minRate;
            ViewData["MinRate"] = maxRate;

            return View(products);
        }

        public IActionResult Compare(string ids)
        {
            if (string.IsNullOrEmpty(ids))
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            var productIds = ids.Split(',').Select(id => int.Parse(id)).ToList();
            var productsToCompare = productRepository.GetAll(expression: e => productIds.Contains(e.Id)).ToList();
            if(productsToCompare.Select(p => p.CategoryId).Distinct().Count() > 1)
            {
                TempData["ErrorMessage"] = "Can't compare producrs form categories.";
                return RedirectToAction("Index", "Home");
            }
            var bestSellers = productsToCompare.OrderByDescending(p => p.SalesCount)
                .Where(p => p.SalesCount >= 2)
                .Take(5).ToList();

            foreach(var item in bestSellers)
            {
                item.IsBestSeller = true;
            }
            return View(productsToCompare);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
