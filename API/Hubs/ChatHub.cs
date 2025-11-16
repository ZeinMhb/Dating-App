using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using API.Services;

namespace API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMessageService _messageService;

    public ChatHub(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public async Task SendMessage(string receiverId, string message)
    {
        var senderId = Context.UserIdentifier;
        if (senderId == null) return;

        try
        {
            var messageEntity = await _messageService.SendMessageAsync(senderId, receiverId, message);
            
            // Send to receiver
            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message, messageEntity.Timestamp);
            
            // Send confirmation to sender
            await Clients.Caller.SendAsync("MessageSent", receiverId, message, messageEntity.Timestamp);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    public async Task JoinConversation(string otherUserId)
    {
        var userId = Context.UserIdentifier;
        if (userId == null) return;

        var groupName = GetConversationGroupName(userId, otherUserId);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    public async Task LeaveConversation(string otherUserId)
    {
        var userId = Context.UserIdentifier;
        if (userId == null) return;

        var groupName = GetConversationGroupName(userId, otherUserId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }

    private static string GetConversationGroupName(string userId1, string userId2)
    {
        return string.CompareOrdinal(userId1, userId2) < 0 
            ? $"conversation_{userId1}_{userId2}" 
            : $"conversation_{userId2}_{userId1}";
    }
}