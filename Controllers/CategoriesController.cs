using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechNest.Models;
using TechNest.Repositories;
using Microsoft.Extensions.Caching.Memory;
using TechNest.Helpers;

namespace TechNest.Controllers;

[Authorize(Roles ="Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryRepository _categories;
    private readonly IMemoryCache _cache;

    public CategoriesController(ICategoryRepository categories,IMemoryCache cache)
    {
        _categories = categories;
        _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _categories.GetAllAsync();
        return View(list.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if(!ModelState.IsValid)
        {
            return View(category);
        }
        await _categories.AddAsync(category);
        _cache.Remove(CacheKeys.Categories);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // var deleted = await _categories.DeleteAsync(id);
        // return Json(new {sucess = deleted});
        var deleted = await _categories.DeleteAsync(id);
        if(deleted)
        {
            _cache.Remove(CacheKeys.Categories);
        }
        return Json(new {success = deleted});
    }
}