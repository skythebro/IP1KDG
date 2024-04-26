using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class FlowController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    public IActionResult Add()
    {
        return View();
    }
    
    public IActionResult Start()
    {
        return View();
    }
}