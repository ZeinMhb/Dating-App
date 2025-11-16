using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using API.Models;
using API.Services;

namespace API.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserService _userService;

    public ProfileController(UserManager<ApplicationUser> userManager, IUserService userService)
    {
        _userManager = userManager;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var userWithPhotos = await _userService.GetUserByIdAsync(user.Id);
        return View(userWithPhotos);
    }

    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var userWithPhotos = await _userService.GetUserByIdAsync(user.Id);
        return View(userWithPhotos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ApplicationUser model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Bio = model.Bio;
        user.DateOfBirth = model.DateOfBirth;
        user.Gender = model.Gender;
        user.InterestedIn = model.InterestedIn;
        user.Location = model.Location;

        await _userService.UpdateUserAsync(user);
        TempData["Success"] = "Profile updated successfully!";
        
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> View(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var user = await _userService.GetUserByIdAsync(id);
        if (user == null) return NotFound();

        return View(user);
    }
}