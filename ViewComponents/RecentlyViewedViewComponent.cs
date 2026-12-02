using Microsoft.AspNetCore.Mvc;
using TechNest.Helpers;
using TechNest.Models;
using TechNest.Repositories;

namespace TechNest.ViewComponents;

public class RecentlyViewedViewComponent : ViewComponent
{
    private readonly IProductRepository _products;

    public RecentlyViewedViewComponent(IProductRepository products)
    {
        _products = products;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ids = HttpContext.Session.GetObject<List<int>>("RecentlyViewed") ?? new List<int>();

        var list = new List<Product>();
        foreach (var id in ids)
        {
            var product = await _products.GetByIdAsync(id);
            if (product != null)
            {
                list.Add(product);
            }
        }

        return View(list);
    }
}