using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace E_Commerce.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task NotifyNewChat(string ChatJson)
        {
            await Clients.All.SendAsync("NewChatAdded", ChatJson);
        }

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }
    }
}
