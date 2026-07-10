using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Models;
using System.Globalization;
using Utility;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]
    public class PaymentController : Controller
    {
        private readonly IPaymentRepository paymentRepository;

        public PaymentController(IPaymentRepository paymentRepository)
        {
            this.paymentRepository = paymentRepository;
        }

        public IActionResult Index(string search, string status = "All", int page = 1, int pageSize = 6)
        {
            var payments = paymentRepository.GetAll([e => e.Order, e => e.Order.User]);
            if(!string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
            {
                if(Enum.TryParse<paymentStaues>(status, true, out var paymentStaues))
                {
                    payments = payments.Where(o => o.Staues == paymentStaues).ToList();
                }
                else
                {
                    TempData["ErrorMessage"] = "Invalid payment status provided.";
                    return RedirectToAction("Index");
                }
            }
            if (!string.IsNullOrEmpty(search))
            {
                payments = payments.Where(p => p.Order.Id.ToString().Contains(search) ||
                (p.Order.User != null && p.Order.User.FullName.ToLower().Contains(search, StringComparison.OrdinalIgnoreCase)));
            }
            ViewBag.SelectedStatus = status;
            var allPayments = payments.Count();
            var totalPages = (int)Math.Ceiling((double)allPayments / pageSize);
            var paymentPages = payments.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            return View("Index",paymentPages);
        }

        public IActionResult PaymentDetails(int id)
        {
            var payment = paymentRepository.GetOne([e => e.Order, e => e.Order.User, e => e.Order.OrderItems],
                e => e.OrderId == id);
            if (payment == null) return RedirectToAction("NotFoundPage", "Home");

            return View(payment);
        }

        [HttpGet]
        public IActionResult Create()
        {
            Payment payment = new Payment();
            ViewBag.PaymentStatus = Enum.GetValues(typeof(paymentStaues)).Cast<paymentStaues>().ToList();
            return View(payment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Payment payment)
        {
            if (ModelState.IsValid)
            {
                paymentRepository.Add(payment);
                TempData["SuccessMessage"] = "Payment created successfully!";
                return RedirectToAction("Index");
            }
            TempData["ErrorMessage"] = "An error occured while creating the patment.";
            return View(payment);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var payment = paymentRepository.GetOne([e => e.Order], e => e.OrderId == id);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Payment payment)
        {
            if (ModelState.IsValid)
            {
                paymentRepository.Update(payment);
                TempData["SuccessMessage"] = "Payment Updated Successfully!";
                return RedirectToAction("Index");
            }
            ViewData["ErrorMessage"] = "An error occured when try to update payment.";
            return View(payment);
        }

        public IActionResult Delete(int id)
        {
            Payment payment = new Payment { Id = id };
            paymentRepository.Delete(payment);
            TempData["SuccessMessage"] = "Payment deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
