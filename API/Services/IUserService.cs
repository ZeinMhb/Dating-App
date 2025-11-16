using API.Models;

namespace API.Services;

public interface IUserService
{
    Task<IEnumerable<ApplicationUser>> GetPotentialMatchesAsync(string userId);
    Task<ApplicationUser?> GetUserByIdAsync(string userId);
    Task UpdateUserAsync(ApplicationUser user);
    Task UpdateLastActiveAsync(string userId);
    Task<bool> UserExistsAsync(string userId);
}