using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechNest.Repositories;

namespace TechNest.Controllers;

[Authorize(Roles = "Customer")]
public class CartController : Controller
{
    private readonly ICartRepository _cart;
    private readonly IProductRepository _products;

    public CartController(ICartRepository cart, IProductRepository products)
    {
        _cart = cart;
        _products = products;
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