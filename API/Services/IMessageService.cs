using API.Models;

namespace API.Services;

public interface IMessageService
{
    Task<Message> SendMessageAsync(string senderId, string receiverId, string content);
    Task<IEnumerable<Message>> GetConversationAsync(string user1Id, string user2Id);
    Task<IEnumerable<Message>> GetUserConversationsAsync(string userId);
    Task MarkMessageAsReadAsync(int messageId);
    Task<int> GetUnreadMessageCountAsync(string userId);
}