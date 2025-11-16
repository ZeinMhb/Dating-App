using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using API.Models;
using API.Services;

namespace API.Controllers;

[Authorize]
public class MessageController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMessageService _messageService;
    private readonly IUserService _userService;

    public MessageController(
        UserManager<ApplicationUser> userManager, 
        IMessageService messageService,
        IUserService userService)
    {
        _userManager = userManager;
        _messageService = messageService;
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var conversations = await _messageService.GetUserConversationsAsync(user.Id);
        
        // Group conversations by the other user
        var groupedConversations = conversations
            .GroupBy(m => m.SenderId == user.Id ? m.ReceiverId : m.SenderId)
            .Select(g => new
            {
                OtherUserId = g.Key,
                LastMessage = g.OrderByDescending(m => m.Timestamp).First()
            })
            .OrderByDescending(c => c.LastMessage.Timestamp)
            .ToList();

        ViewBag.Conversations = groupedConversations;
        return View();
    }

    public async Task<IActionResult> Chat(string userId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return NotFound();

        var otherUser = await _userService.GetUserByIdAsync(userId);
        if (otherUser == null) return NotFound();

        var messages = await _messageService.GetConversationAsync(currentUser.Id, userId);
        
        ViewBag.OtherUser = otherUser;
        ViewBag.CurrentUserId = currentUser.Id;
        
        return View(messages);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(string receiverId, string content)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        try
        {
            var message = await _messageService.SendMessageAsync(user.Id, receiverId, content);
            return Json(new { 
                success = true, 
                messageId = message.Id,
                timestamp = message.Timestamp.ToString("HH:mm")
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Failed to send message" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsRead(int messageId)
    {
        await _messageService.MarkMessageAsReadAsync(messageId);
        return Json(new { success = true });
    }
}