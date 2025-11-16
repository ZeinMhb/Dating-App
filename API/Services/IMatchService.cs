using API.Models;

namespace API.Services;

public interface IMatchService
{
    Task<bool> LikeUserAsync(string sourceUserId, string targetUserId);
    Task<bool> DislikeUserAsync(string sourceUserId, string targetUserId);
    Task<IEnumerable<ApplicationUser>> GetMatchesAsync(string userId);
    Task<bool> IsMatchAsync(string user1Id, string user2Id);
}