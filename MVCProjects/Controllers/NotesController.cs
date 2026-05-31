using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class NotesController : Controller
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? category)
    {
        var query = _db.Notes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(n => n.Title.Contains(search) || n.Content.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(n => n.Category == category);
        }

        var notes = await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        var categories = await _db.Notes
            .Select(n => n.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = categories;

        return View(notes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Note());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Note note)
    {
        if (!ModelState.IsValid)
        {
            return View(note);
        }

        note.CreatedAt = DateTime.UtcNow;
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _db.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
