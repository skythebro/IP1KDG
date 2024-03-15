using Microsoft.AspNetCore.Mvc;

namespace UI.MVC.Controllers;

public class ThemeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}