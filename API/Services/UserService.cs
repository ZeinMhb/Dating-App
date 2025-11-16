using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApplicationUser>> GetPotentialMatchesAsync(string userId)
    {
        var currentUser = await _context.Users
            .Include(u => u.LikedUsers)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (currentUser == null) return new List<ApplicationUser>();

        var likedUserIds = currentUser.LikedUsers.Select(l => l.TargetUserId).ToList();
        likedUserIds.Add(userId); // Exclude current user

        return await _context.Users
            .Include(u => u.Photos)
            .Where(u => !likedUserIds.Contains(u.Id) && 
                       u.IsActive && 
                       u.InterestedIn == currentUser.Gender &&
                       currentUser.InterestedIn == u.Gender)
            .OrderBy(u => Guid.NewGuid()) // Random order
            .Take(10)
            .ToListAsync();
    }

    public async Task<ApplicationUser?> GetUserByIdAsync(string userId)
    {
        return await _context.Users
            .Include(u => u.Photos)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task UpdateUserAsync(ApplicationUser user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateLastActiveAsync(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.LastActive = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> UserExistsAsync(string userId)
    {
        return await _context.Users.AnyAsync(u => u.Id == userId);
    }
}