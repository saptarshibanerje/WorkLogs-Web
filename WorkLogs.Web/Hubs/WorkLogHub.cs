using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace WorkLogs.Web.Hubs
{
    public class WorkLogHub : Hub
    {
        public async Task SendWorkLogUpdate(string userId, string message)
        {
            await Clients.All.SendAsync("ReceiveWorkLogUpdate", userId, message);
        }

        public async Task NotifyWorkLogCreated(int entryId, string userName)
        {
            await Clients.All.SendAsync("WorkLogCreated", entryId, userName);
        }

        public async Task NotifyWorkLogUpdated(int entryId, string userName)
        {
            await Clients.All.SendAsync("WorkLogUpdated", entryId, userName);
        }

        public async Task NotifyWorkLogDeleted(int entryId, string userName)
        {
            await Clients.All.SendAsync("WorkLogDeleted", entryId, userName);
        }

        public async Task JoinUserGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
        }

        public async Task LeaveUserGroup(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user-{userId}");
        }
    }
}
