using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TechNest.Repositories;

namespace TechNest.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    private readonly ICartRepository _cart;

    public CartSummaryViewComponent(ICartRepository cart)
    {
        _cart = cart;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!UserClaimsPrincipal.IsInRole("Customer"))
        {
            return Content(string.Empty);
        }

        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var count = await _cart.CountAsync(userId);
        return View(count);
    }
}