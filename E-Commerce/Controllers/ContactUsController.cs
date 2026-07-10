using DataAccess.Repository.IRepository;
using E_Commerce.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Models;
using Stripe;
using System.Security.Claims;

namespace E_Commerce.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly IContactUsRepository contactUsRepository;
        private readonly IHubContext<NotificationHub> hubContext;


        public ContactUsController(IContactUsRepository contactUsRepository,
             IHubContext<NotificationHub> hubContext)
        {
            this.contactUsRepository = contactUsRepository;
            this.hubContext = hubContext;
        }

        // get
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var message = await contactUsRepository.GetMessageWithUserId(userId);

            ViewBag.UnreadCount = await contactUsRepository.GetUserUnreadCountAsync(userId);
            return View(message);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactUs contactUs)
        {
            if (ModelState.IsValid)
            {
                contactUs.UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                contactUs.SubmissionDate = DateTime.Now;
                contactUs.IsRead = false;

                contactUsRepository.Add(contactUs);

                await hubContext.Clients.Group("Admins").SendAsync("ReceiveContact", new
                {
                    Id = contactUs.Id,
                    Name = contactUs.Name,
                    Request = contactUs.Request.ToString(),
                    Message = contactUs.UserRequestingString,
                    Time = contactUs.SubmissionDate.ToString("g")
                });
                var unreadCount = await contactUsRepository.CountAsync();
                await hubContext.Clients.Group("Admins").SendAsync("UpdatedUnreadMessage", unreadCount);

                TempData["Success"] = "Message send successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} => {error.ErrorMessage}");
                    }
                }
            }
            return View(contactUs);
        } 

        public async Task<IActionResult> ViewResponse(int id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var message = await contactUsRepository.GetOneMessageWithUserId(userId, id) ;
            if (message == null) return NotFound();

            if(!message.IsRead && !string.IsNullOrEmpty(message.AdminRespone))
            {
                message.IsRead = true;
                contactUsRepository.Update(message);

                var unreadCount = await contactUsRepository.GetUserUnreadCountAsync(userId);
                await hubContext.Clients.User(userId).SendAsync("UpdatedUnreadMessage", unreadCount);
            }
            return View(message);
        }

        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var count = 0;

            if (User.IsInRole("Admin")) count = await contactUsRepository.CountAsync();
            else count = await contactUsRepository.GetUserUnreadCountAsync(userId);

            return Json(count);
        }

        [HttpPost]
        public async Task<IActionResult> GetNotifications()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var query = contactUsRepository.AsQueryable();

            if (User.IsInRole("Admin")) query = query.Where(c => !c.IsRead)
                    .OrderByDescending(c => c.SubmissionDate);
            else query = query.Where(c => c.UserId == userId && c.IsResponded)
                    .OrderByDescending(c => c.SubmissionDate);

            var notifications = await query.Select(c => new
            {
                id = c.Id,
                title = User.IsInRole("Admin") ? $"New message From {c.Name}" : $"Respone for {c.Request}",
                message = User.IsInRole("Admin") ? c.UserRequestingString : c.AdminRespone,
                time = User.IsInRole("Admin") ? c.SubmissionDate.ToString("g") :
                    (c.ResponseTime.HasValue ? c.ResponseTime.Value.ToString("g") : "")
            }).ToListAsync();

            return Json(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await contactUsRepository.GetByIdAsync(id);
            if (message == null) return NotFound();

            message.IsRead = true;
            contactUsRepository.Update(message);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var unreadCount = await contactUsRepository.GetUserUnreadCountAsync(userId);
            await hubContext.Clients.User(userId).SendAsync("UpdatedUnreadMessage", unreadCount);

            return Ok();
        }
    }
}
