using ForexRealtimeApi.Models;
using Microsoft.AspNetCore.SignalR;

namespace ForexRealtimeApi.Hubs
{
    public class PriceHub : Hub
    {
        // This is called by your price update service / controller
        public async Task SendPrice(Price price)
        {
            await Clients.All.SendAsync("ReceivePrice", price);
        }

        // Your existing message method (optional)
        public async Task SendMessage(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
