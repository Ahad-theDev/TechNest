using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TechNest.Helpers;
using TechNest.Models;
using TechNest.Repositories;

namespace TechNest.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICategoryRepository _categories;
    private readonly IMemoryCache _cache;

    public HomeController(ILogger<HomeController> logger, ICategoryRepository categories, IMemoryCache cache)
    {
        _logger = logger;
        _categories = categories;
        _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _cache.GetOrCreateAsync(CacheKeys.Categories, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            _logger.LogInformation("Cache MISS: loading categories from the database");

            var fromDb = await _categories.GetAllAsync();
            return fromDb.ToList();
        });

        return View(categories ?? new List<Category>());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}