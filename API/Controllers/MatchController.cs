using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using API.Models;
using API.Services;

namespace API.Controllers;

[Authorize]
public class MatchController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMatchService _matchService;

    public MatchController(UserManager<ApplicationUser> userManager, IMatchService matchService)
    {
        _userManager = userManager;
        _matchService = matchService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var matches = await _matchService.GetMatchesAsync(user.Id);
        return View(matches);
    }

    [HttpPost]
    public async Task<IActionResult> Like(string targetUserId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        var result = await _matchService.LikeUserAsync(user.Id, targetUserId);
        var isMatch = await _matchService.IsMatchAsync(user.Id, targetUserId);

        return Json(new { 
            success = result, 
            isMatch = isMatch,
            message = isMatch ? "It's a match! 💖" : "Like sent!"
        });
    }

    [HttpPost]
    public async Task<IActionResult> Dislike(string targetUserId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        var result = await _matchService.DislikeUserAsync(user.Id, targetUserId);
        return Json(new { success = result });
    }
}