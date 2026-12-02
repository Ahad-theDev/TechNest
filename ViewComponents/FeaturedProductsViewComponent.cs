using Microsoft.AspNetCore.Mvc;
using TechNest.Repositories;

namespace TechNest.ViewComponents;

public class FeaturedProductsViewComponent : ViewComponent
{
    private readonly IProductRepository _products;

    public FeaturedProductsViewComponent(IProductRepository products)
    {
        _products = products;
    }

    public async Task<IViewComponentResult> InvokeAsync(int count = 3)
    {
        var all = await _products.SearchAsync("");
        var featured = all.OrderByDescending(p => p.Id).Take(count).ToList();
        return View(featured);
    }
}