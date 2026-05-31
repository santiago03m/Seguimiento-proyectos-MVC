using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class RecipesController : Controller
{
    private readonly AppDbContext _db;

    public RecipesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? foodType, string? ingredient)
    {
        var query = _db.Recipes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.Title.Contains(search) || r.Ingredients.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(ingredient))
        {
            query = query.Where(r => r.Ingredients.Contains(ingredient));
        }

        if (!string.IsNullOrWhiteSpace(foodType))
        {
            query = query.Where(r => r.FoodType == foodType);
        }

        var recipes = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var foodTypes = await _db.Recipes
            .Select(r => r.FoodType)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Ingredient = ingredient;
        ViewBag.FoodType = foodType;
        ViewBag.FoodTypes = foodTypes;

        return View(recipes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Recipe());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Recipe recipe)
    {
        if (!ModelState.IsValid)
        {
            return View(recipe);
        }

        recipe.CreatedAt = DateTime.UtcNow;
        _db.Recipes.Add(recipe);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var recipe = await _db.Recipes.FindAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _db.Recipes.FindAsync(id);
        if (recipe is null)
        {
            return NotFound();
        }

        _db.Recipes.Remove(recipe);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
