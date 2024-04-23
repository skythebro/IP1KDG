using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class FlowController : Controller
{
    private readonly ILogger<FlowController> _logger;

    public FlowController(ILogger<FlowController> logger)
    {
        _logger = logger;
    }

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

    public IActionResult FlowEditor()
    {
        return View();
    }
    
    public IActionResult Start()
    {
        return View();
    }
}