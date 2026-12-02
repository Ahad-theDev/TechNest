using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechNest.Models;
using TechNest.Repositories;

namespace TechNest.Controllers;

[Authorize(Roles ="Admin")]
public class NotificationsController : Controller
{
    private readonly IRepository<Notification> _notifications;

    public NotificationsController(IRepository<Notification> notifications)
    {
        _notifications = notifications;
    }

    public async Task<IActionResult> Index()
    {
        var all = await _notifications.GetAllAsync();
        return View(all.OrderByDescending(n=>n.CreatedAt).ToList());
    }
}