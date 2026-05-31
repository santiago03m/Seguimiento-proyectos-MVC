using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class EventsController : Controller
{
    private readonly AppDbContext _db;

    public EventsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var eventsList = await _db.Events
            .OrderBy(e => e.EventDate)
            .ToListAsync();

        return View(eventsList);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Event());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Event model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Events.Add(model);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Events.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Event model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Events.Update(model);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Events.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        _db.Events.Remove(item);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
