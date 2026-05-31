using Microsoft.AspNetCore.Mvc;

namespace MVCProjects.Controllers;

public class StopwatchController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
