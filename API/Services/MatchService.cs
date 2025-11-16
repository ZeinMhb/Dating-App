using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class MatchService : IMatchService
{
    private readonly ApplicationDbContext _context;

    public MatchService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> LikeUserAsync(string sourceUserId, string targetUserId)
    {
        // Check if already liked
        var existingLike = await _context.Likes
            .FirstOrDefaultAsync(l => l.SourceUserId == sourceUserId && l.TargetUserId == targetUserId);

        if (existingLike != null) return false;

        // Add the like
        var like = new Like
        {
            SourceUserId = sourceUserId,
            TargetUserId = targetUserId
        };

        _context.Likes.Add(like);

        // Check if it's a match (both users liked each other)
        var reciprocalLike = await _context.Likes
            .FirstOrDefaultAsync(l => l.SourceUserId == targetUserId && l.TargetUserId == sourceUserId);

        if (reciprocalLike != null)
        {
            // Create a match
            var match = new Match
            {
                User1Id = sourceUserId,
                User2Id = targetUserId
            };

            _context.Matches.Add(match);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DislikeUserAsync(string sourceUserId, string targetUserId)
    {
        // For now, we'll just track that the user was shown but not store dislikes
        // This could be expanded to store dislikes if needed
        return true;
    }

    public async Task<IEnumerable<ApplicationUser>> GetMatchesAsync(string userId)
    {
        var matches = await _context.Matches
            .Where(m => (m.User1Id == userId || m.User2Id == userId) && m.IsActive)
            .Select(m => m.User1Id == userId ? m.User2 : m.User1)
            .Include(u => u.Photos)
            .ToListAsync();

        return matches;
    }

    public async Task<bool> IsMatchAsync(string user1Id, string user2Id)
    {
        return await _context.Matches
            .AnyAsync(m => ((m.User1Id == user1Id && m.User2Id == user2Id) ||
                           (m.User1Id == user2Id && m.User2Id == user1Id)) && m.IsActive);
    }
}