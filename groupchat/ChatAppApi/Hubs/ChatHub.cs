using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ChatAppApi.Hubs
{
    public class ChatHub : Hub
    {
        // Broadcast a message to everyone
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
