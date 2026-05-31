using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class TasksController : Controller
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await _db.TaskItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(tasks);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItem taskItem)
    {
        if (!ModelState.IsValid)
        {
            return View(taskItem);
        }

        taskItem.CreatedAt = DateTime.UtcNow;
        _db.TaskItems.Add(taskItem);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        task.IsCompleted = true;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task is null)
        {
            return NotFound();
        }

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
