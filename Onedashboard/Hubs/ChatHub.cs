using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace OneDashboard.Hubs
{
    public class ChatHub : Hub
    {
        private class ConnectionsUser
        {
            public required int EmpID { get; set; }
            public required string ConnectionId { get; set; }
        }

        private static readonly HashSet<ConnectionsUser> _connections = new HashSet<ConnectionsUser>();

        [Authorize]
        public async Task SendMessageUser(int EmpID, string message)
        {
            var connectionIds = _connections
                .Where(c => c.EmpID == EmpID)
                .Select(c => c.ConnectionId)
                .ToList();

            var user = Context.User?.Identity?.Name ?? "Anonymous";

            foreach (var connectionId in connectionIds)
            {
                await Clients.Client(connectionId).SendAsync("ReceiveMessage", user, message);
            }
        }

        [Authorize]
        public async Task SendNotificationALL(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }

        [Authorize]
        public async Task SendNotificationUser(int EmpID, string message)
        {
            var connectionIds = _connections
                .Where(c => c.EmpID == EmpID)
                .Select(c => c.ConnectionId)
                .ToList();

            var user = Context.User?.Identity?.Name ?? "Anonymous";

            foreach (var connectionId in connectionIds)
            {
                await Clients.Client(connectionId).SendAsync("ReceiveNotification", user, message);
            }
        }

        [Authorize]
        public override Task OnConnectedAsync()
        {
            //var user = Context.User?.Identity?.Name ?? "Anonymous";
            var EmpID = int.TryParse(Context.User?.FindFirst("EmpID")?.Value, out var empId) ? empId : 0;
            var connection = new ConnectionsUser
            {
                EmpID = EmpID,
                ConnectionId = Context.ConnectionId
            };
            _connections.Add(connection);
            return base.OnConnectedAsync();
        }

        [Authorize]
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionToRemove = _connections.FirstOrDefault(c => c.ConnectionId == Context.ConnectionId);
            if (connectionToRemove != null)
            {
                _connections.Remove(connectionToRemove);
            }
            return base.OnDisconnectedAsync(exception);
        }

        [Authorize]
        // This method can be called from the client
        public Task<List<string>> GetAllConnectionIds()
        {
            return Task.FromResult(_connections.Select(c => c.EmpID.ToString()).ToList());
        }
        
    }
}
