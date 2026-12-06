using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechNest.Repositories;
using TechNest.Hubs;
using Microsoft.AspNetCore.SignalR;
using TechNest.Models;
namespace TechNest.Controllers;

[Authorize(Roles = "Customer")]
public class CartController : Controller
{
    private readonly ICartRepository _cart;
    private readonly IProductRepository _products;
    private readonly IRepository<Notification> _notifications;
    private readonly IHubContext<NotificationHub> _hub;

    public CartController(
        ICartRepository cart,
        IProductRepository products,
        IRepository<Notification> notifications,
        IHubContext<NotificationHub> hub)
    {
        _cart = cart;
        _products = products;
        _notifications = notifications;
        _hub = hub;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await _cart.GetByUserAsync(UserId);
        return View(items.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        var product = await _products.GetByIdAsync(productId);
        if (product == null)
        {
            return Json(new { success = false, message = "Product not found." });
        }
        if (product.Stock <= 0)
        {
            return Json(new { success = false, message = "Out of stock." });
        }

        await _cart.AddOrIncreaseAsync(UserId, productId);
        var count = await _cart.CountAsync(UserId);
        var message = $"{User.Identity?.Name} added \"{product.Name}\" to the cart";
        await _notifications.AddAsync(new Notification { Message = message });
        await _hub.Clients.Group("Admins").SendAsync("ReceiveNotification", message);
        return Json(new { success = true, count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var removed = await _cart.RemoveAsync(UserId, id);
        var items = await _cart.GetByUserAsync(UserId);
        var count = await _cart.CountAsync(UserId);
        var total = items.Sum(i => i.LineTotal);
        return Json(new { success = removed, count, total });
    }
}