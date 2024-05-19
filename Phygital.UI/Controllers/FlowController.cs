using System.Diagnostics;
using Phygital.BL;
using Microsoft.AspNetCore.Mvc;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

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
        return View(new FlowEditorViewModel(_flowManager.GetFlowAsJson(_flowManager.GetAllFlows().First().Id),_flowManager.GetAllFlows().First().Id));
    }
    
    [HttpPost]
    public IActionResult SaveFlow(int flowId ,string flowJson)
    {
        _flowManager.SaveFlow(flowId, flowJson);
        return View();
    }
    
    public IActionResult Start()
    {
        return View();
    }
}