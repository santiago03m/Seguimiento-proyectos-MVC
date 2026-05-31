using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjects.Data;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class ExpenseController : Controller
{
    private readonly AppDbContext _db;

    public ExpenseController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? month, int? year)
    {
        var now = DateTime.Today;
        var selectedMonth = month ?? now.Month;
        var selectedYear = year ?? now.Year;

        var expensesQuery = _db.Expenses.AsQueryable();
        if (month.HasValue || year.HasValue)
        {
            expensesQuery = expensesQuery.Where(e => e.Date.Month == selectedMonth && e.Date.Year == selectedYear);
        }

        var expenses = await expensesQuery
            .OrderByDescending(e => e.Date)
            .ToListAsync();

        var monthTotal = await _db.Expenses
            .Where(e => e.Date.Month == now.Month && e.Date.Year == now.Year)
            .SumAsync(e => (decimal?)e.Amount) ?? 0m;

        ViewBag.SelectedMonth = selectedMonth;
        ViewBag.SelectedYear = selectedYear;
        ViewBag.CurrentMonthTotal = monthTotal;

        return View(expenses);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Expense());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense expense)
    {
        if (!ModelState.IsValid)
        {
            return View(expense);
        }

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
