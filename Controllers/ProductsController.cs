using Microsoft.AspNetCore.Mvc;
using TechNest.Repositories;
using TechNest.Helpers;

namespace TechNest.Controllers;

public class ProductsController : Controller
{
    private readonly IProductRepository _products;

    public ProductsController(IProductRepository products)
    {
        _products = products;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _products.SearchAsync("");
        return View(list.ToList());
    }

    public async Task<IActionResult> Search(string term)
    {
        var list = await _products.SearchAsync(term ?? "");
        return PartialView("_ProductCards", list.ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var recent = HttpContext.Session.GetObject<List<int>>("RecentlyViewed") ?? new List<int>();
        recent.Remove(id);
        recent.Insert(0, id);
        if (recent.Count > 4)
        {
            recent = recent.Take(4).ToList();
        }
        HttpContext.Session.SetObject("RecentlyViewed", recent);

        return View(product);
    }
}