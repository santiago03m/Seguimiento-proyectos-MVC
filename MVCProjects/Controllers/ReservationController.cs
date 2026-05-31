using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class ReservationController : Controller
{
    private readonly AppDbContext _db;

    public ReservationController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var reservations = await _db.Reservations
            .OrderByDescending(r => r.Date)
            .ToListAsync();

        return View(reservations);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Reservation());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Reservation reservation)
    {
        if (!ModelState.IsValid)
        {
            return View(reservation);
        }

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var reservation = await _db.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }

        reservation.IsConfirmed = true;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
