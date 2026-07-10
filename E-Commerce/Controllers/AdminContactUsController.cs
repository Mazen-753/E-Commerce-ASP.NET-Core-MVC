using DataAccess;
using DataAccess.Repository.IRepository;
using E_Commerce.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Models;
using Utility;

namespace E_Commerce.Controllers
{
    [Authorize(Roles = SD.Admin)]
    public class AdminContactUsController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IContactUsRepository contactUsRepository;
        private readonly IHubContext<NotificationHub> hubContext;

        public AdminContactUsController(ApplicationDbContext context,
            IHubContext<NotificationHub> hubContext,
            IContactUsRepository contactUsRepository)
        {
            this.context = context;
            this.hubContext = hubContext;
            this.contactUsRepository = contactUsRepository;
        }

        public async Task<IActionResult> Index()
        {
            var message = await contactUsRepository.GetMessagesWithUserOrderedAsync();

            return View(message);
        }

        public async Task<IActionResult> Details(int id)
        {
            var message = contactUsRepository.GetOne([e => e.User], e => e.Id == id);
            if (message == null) return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                contactUsRepository.Update(message);
            }
            return View(message);
        }

        [HttpGet]
        public async Task<IActionResult> Respond(int id)
        {
            var message = contactUsRepository.GetOne([e => e.User], e => e.Id == id);
            if (message == null) return NotFound();
            return View(message);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int id, [Bind("Id, AdminRespone")] ContactUs contact)
        {
            var message = contactUsRepository.GetOne([e => e.User], e => e.Id == id);
            if (message == null) return NotFound();

            message.AdminRespone = contact.AdminRespone;
            message.ResponseTime = DateTime.Now;
            message.IsResponded = true;

            contactUsRepository.Update(message);

            await hubContext.Clients.User(message.UserId)
                .SendAsync("ReviewAdminResponse", new
                {
                    Id = message.Id,
                    Title = $"Respone for {message.Request}",
                    Message = message.AdminRespone,
                    Time = message.ResponseTime?.ToString("g")

                });
            var unreadCount = contactUsRepository.CountAsync();
            await hubContext.Clients.Group("Admins").SendAsync("UpdateUnreadCount", unreadCount);

            TempData["Success"] = "Respone send Suceessfully!";
            return RedirectToAction(nameof(Details), new {id});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var message = contactUsRepository.GetOne([], e => e.Id == id);
            if (message == null) return Json(new { success = false, message = "Message not found." });
            contactUsRepository.Delete(message);
            return Json(new { success = true, message = "Message deleted successfully." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = contactUsRepository.GetOne([], e => e.Id == id);
            if (message == null) return Json(new { sucess = false });

            message.IsRead = true;
            contactUsRepository.Update(message);
            var unreadCount = contactUsRepository.CountAsync();
            await hubContext.Clients.Group("Admins").SendAsync("UpdateUnreadCount", unreadCount);

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var count = contactUsRepository.CountAsync();
            return Json(count);
        }


    }
}
