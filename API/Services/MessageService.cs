using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class MessageService : IMessageService
{
    private readonly ApplicationDbContext _context;
    private readonly IMatchService _matchService;

    public MessageService(ApplicationDbContext context, IMatchService matchService)
    {
        _context = context;
        _matchService = matchService;
    }

    public async Task<Message> SendMessageAsync(string senderId, string receiverId, string content)
    {
        // Check if users are matched
        var isMatch = await _matchService.IsMatchAsync(senderId, receiverId);
        if (!isMatch)
        {
            throw new UnauthorizedAccessException("Users are not matched");
        }

        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            Timestamp = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return message;
    }

    public async Task<IEnumerable<Message>> GetConversationAsync(string user1Id, string user2Id)
    {
        return await _context.Messages
            .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                       (m.SenderId == user2Id && m.ReceiverId == user1Id))
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetUserConversationsAsync(string userId)
    {
        return await _context.Messages
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task MarkMessageAsReadAsync(int messageId)
    {
        var message = await _context.Messages.FindAsync(messageId);
        if (message != null)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetUnreadMessageCountAsync(string userId)
    {
        return await _context.Messages
            .CountAsync(m => m.ReceiverId == userId && !m.IsRead);
    }
}