using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Utility;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }
        public IActionResult Index()
        {
            var Categories = categoryRepository.GetAll();
            return View(Categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            Category category = new Category();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Add(category);
                TempData["SuccessMessage"] = "Category created successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed to create new category, please try again";
            return View(category);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var Category = categoryRepository.GetOne([], expression: e => e.Id == id);
            if(Category == null)
            {
                TempData["ErrorMessage"] = "Category not found.";
                return RedirectToAction("NotFoundPage", "Home");
            }
            return View(Category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Update(category);
                TempData["SuccessMessage"] = "Category updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed to update category, please try again.";
            return View(category);
        }

        public IActionResult Delete(int id)
        {
            Category category = new Category() { Id = id };
            categoryRepository.Delete(category);
            TempData["SucessMessage"] = "Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

    }

}
