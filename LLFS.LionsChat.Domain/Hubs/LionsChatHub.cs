using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace LLFS.LionsChat.Domain.Hubs;

public class LionsChatHub : Hub
{

    private static readonly ConcurrentDictionary<string, HashSet<string>> UserRooms = new();

    public async Task JoinRoom(string roomName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync("ReceiveMessage", "System", $"{Context.ConnectionId} has joined {roomName}");
    }

    public async Task SendMessage(string roomName, string user, string message)
    {
        await Clients.Group(roomName).SendAsync("ReceiveMessage", user, message);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (UserRooms.TryRemove(Context.ConnectionId, out var rooms))
        {
            foreach (var room in rooms)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, room);
            }
        }
        await base.OnDisconnectedAsync(exception);
    }
}
