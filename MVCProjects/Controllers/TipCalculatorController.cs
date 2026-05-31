using Microsoft.AspNetCore.Mvc;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class TipCalculatorController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new TipCalculatorViewModel
        {
            TipPercentage = 10
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(TipCalculatorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.TipAmount = Math.Round(model.BillAmount * (model.TipPercentage / 100m), 2);
        model.TotalAmount = Math.Round(model.BillAmount + model.TipAmount, 2);

        return View(model);
    }
}
