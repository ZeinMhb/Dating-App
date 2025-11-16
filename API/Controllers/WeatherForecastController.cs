using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using API.Models;
using API.Services;

namespace API.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserService _userService;

    public HomeController(UserManager<ApplicationUser> userManager, IUserService userService)
    {
        _userManager = userManager;
        _userService = userService;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Discover");
        }
        return View();
    }

    public async Task<IActionResult> Discover()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index");

        await _userService.UpdateLastActiveAsync(user.Id);
        var potentialMatches = await _userService.GetPotentialMatchesAsync(user.Id);
        
        return View(potentialMatches);
    }

    [AllowAnonymous]
    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
