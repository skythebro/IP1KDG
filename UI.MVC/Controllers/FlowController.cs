using System.Diagnostics;
using BL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class FlowController : Controller
{
    private readonly ILogger<FlowController> _logger;
    private readonly IFlowManager _flowManager;

    public FlowController(ILogger<FlowController> logger, IFlowManager flowManager)
    {
        _logger = logger;
        _flowManager = flowManager;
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
    
    [HttpGet]
    public IActionResult FlowEditor()
    {
        return View(new FlowEditorViewModel(_flowManager.GetFlowAsJson(1)));
    }
    
    [HttpPost]
    public IActionResult SaveFlow(string flowJson)
    {
        _flowManager.SaveFlow(1, flowJson);
        return View();
    }
    
    public IActionResult Start()
    {
        return View();
    }
}