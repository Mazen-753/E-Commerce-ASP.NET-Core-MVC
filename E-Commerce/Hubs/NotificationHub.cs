using DataAccess;
using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Models;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace E_Commerce.Hubs
{
    public class NotificationHub : Hub
    {
        private static readonly ConcurrentDictionary<string, List<string>> _userConnections = new();
        private readonly IMessageRepository messageRepository;
        private readonly IContactUsRepository contactUsRepository;
        public NotificationHub(IMessageRepository messageRepository, IContactUsRepository contactUsRepository)
        {
            this.messageRepository = messageRepository;
            this.contactUsRepository = contactUsRepository;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                _userConnections.AddOrUpdate(userId,
                    new List<string> { Context.ConnectionId },
                    (key, existingList) =>
                    {
                        existingList.Add(Context.ConnectionId);
                        return existingList;
                    });
                if (Context.User.IsInRole("Admin"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                    var unreadCount = await contactUsRepository.CountAsync();
                    await Clients.Caller.SendAsync("UpdateUnreadCount", unreadCount);
                }
                else
                {
                    var userUnread = await contactUsRepository.GetUserUnreadCountAsync(userId);
                    await Clients.Caller.SendAsync("UpdateUnreadCount", userUnread);
                }
            }
                await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                if(_userConnections.TryGetValue(userId, out var connections))
                {
                    connections.Remove(Context.ConnectionId);
                    if (connections.Count() == 0) _userConnections.TryRemove(userId, out _);
                }
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admins");
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task NotifyNewContact(ContactUs contact)
        {
            await Clients.Group("Admins").SendAsync("ReceiveContact", new 
            {
                contact.Id,
                contact.Name,
                RequestType = contact.Request.ToString(),
                Messagetype = contact.UserRequestingString,
                Time = contact.SubmissionDate.ToString("g")
            });
            var unreadCount = await contactUsRepository.CountAsync();
            await Clients.Group("Admins").SendAsync("UpdateUnreadCount", unreadCount);
        }

        public async Task NotifyAdminResponse(ContactUs contact)
        {
            await Clients.User(contact.UserId).SendAsync("ReceiveAdminResponse", new
            {
                contact.Id,
                Time = contact.ResponseTime?.ToString("g"),
                Message = contact.AdminRespone,
                Title = $"response for {contact.Request}"
            });
            var unreadCount = await contactUsRepository.GetUserUnreadCountAsync(contact.UserId);
            await Clients.User(contact.UserId).SendAsync("UpdateUnreadCount", unreadCount);
        }
    }
}
