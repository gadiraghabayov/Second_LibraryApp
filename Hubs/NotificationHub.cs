using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using LibraryApp.Api.Services.Interfaces;

namespace LibraryApp.Api.Hubs
{
    public class NotificationHub : Hub  
    {
        private readonly ICacheService _cacheService;

        public NotificationHub(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }
        public override async Task OnConnectedAsync()
        {
            string? userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null)
                await _cacheService.SetAsync($"connection_{userId}", Context.ConnectionId, TimeSpan.FromHours(24));

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string? userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null)
                await _cacheService.RemoveAsync($"connection_{userId}");

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
         
        public static async Task<string?> GetConnectionId(ICacheService cacheService, string userId)
        {
            return await cacheService.GetAsync<string>($"connection_{userId}");
        }
    } 
}
