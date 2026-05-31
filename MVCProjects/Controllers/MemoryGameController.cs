using Microsoft.AspNetCore.Mvc;

namespace MVCProjects.Controllers;

public class MemoryGameController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
