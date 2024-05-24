using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Phygital.BL;
using Microsoft.AspNetCore.Mvc;
using Phygital.Domain.Flows;
using Phygital.Domain.Themes;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class FlowController : Controller
{
    private readonly IFlowManager _flowManager;
    private readonly IUsersManager _usersManager;
    private readonly IThemeManager _themeManager;
    private readonly UnitOfWork _uow;

    public FlowController(ILogger<FlowController> logger, IFlowManager flowManager,
        IUsersManager usersManager, IThemeManager themeManager, UnitOfWork uow)
    {
        _flowManager = flowManager;
        _usersManager = usersManager;
        _themeManager = themeManager;
        _uow = uow;
    }

    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Index()
    {
        int platformId = await _usersManager.GetSubplatformByUser(User);
        var subthemes = await _themeManager.GetAllSubThemes(platformId);
        return View(subthemes);
        
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Authorize(Roles = "Manager")]
    [HttpGet]
    public async Task<IActionResult> AddFlow()
    {
        int platformId = await _usersManager.GetSubplatformByUser(User);
        var subthemes = await _themeManager.GetAllSubThemes(platformId);
        return View(subthemes);
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    public IActionResult AddAndEditFlow(int subThemeId ,string flowName, string flowDescription, bool linearFlow = false)
    {
        var flow = _flowManager.AddAndReturnFlow(subThemeId, flowName, flowDescription, User.Identity.Name, linearFlow);
        return RedirectToAction("FlowEditor", new { flowId = flow.Id });
    }

    [HttpGet]
    [Authorize(Roles = "Manager")]
    public IActionResult FlowEditor(int flowId)
    {
        return View(new FlowEditorViewModel(_flowManager.GetFlowAsJson(flowId), flowId, _flowManager.GetFlowTitle(flowId)));
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public IActionResult SaveFlow(int flowId, string flowTitle, string flowJson)
    {
        var flow = _flowManager.GetFlow(flowId);
        flow.Name = flowTitle;
        _flowManager.SaveFlow(flowId, flowJson,flow.Name);
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Manager")]
    public IActionResult Start()
    {
        return View();
    }
    
    [Authorize(Roles = "Manager")]
    public IActionResult DeleteFlow(int id)
    {
        _uow.BeginTransaction();
        _flowManager.DeleteFlow(id);
        _uow.Commit();
        return RedirectToAction("Index", "Flow");
    }
}