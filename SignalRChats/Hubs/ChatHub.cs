using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;

namespace SignalRChats.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private IDistributedCache _distributedCache;
        public ChatHub(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public override async Task OnConnectedAsync()
        {
            var UserEmail = Context.User?.FindFirst("email")?.Value.ToLower();
            if (!String.IsNullOrEmpty(UserEmail))
            {
                await _distributedCache.SetStringAsync(UserEmail, Context.ConnectionId);
            }
            await base.OnConnectedAsync();
        }

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        
        public async Task SendPrivateMessage(string ReceiverId, string senderId, string Message)
        {
            var connectionId = await _distributedCache.GetStringAsync(ReceiverId.ToLower());
            if (connectionId != null)
            {
                await Clients.Client(connectionId).SendAsync("ReceivePrivateMessage", senderId.ToLower(), Message);
            }
        }
    }
}
