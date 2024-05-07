using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Platforms;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class SubPlatformController : Controller
{
    private readonly IPlatformsManager _platformsManager;
    private readonly UnitOfWork _uow;

    public SubPlatformController(IPlatformsManager platformsManager, UnitOfWork uow)
    {
        _platformsManager = platformsManager;
        _uow = uow;
    }

    public IActionResult Index()
    {
        var subPlatforms = _platformsManager.GetAllSubPlatforms();
        return View(subPlatforms);
    }

    public IActionResult Add()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Add(CreateSubPlatformViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        var existingTheme = _platformsManager.GetSubPlatformByName(model.Name);
        if (existingTheme != null)
        {
            ModelState.AddModelError("", "A theme with the same name already exists.");
            return View(model);
        }
        
        SubPlatform subPlatform = new SubPlatform(model.Name, model.Description);
        
        _uow.BeginTransaction();
        _platformsManager.AddSubPlatform(subPlatform);
        _uow.Commit();

        return RedirectToAction("index", "SubPlatform");
    }
    
    public IActionResult Delete(int id)
    {
        _uow.BeginTransaction();
        _platformsManager.DeleteSubPlatform(id);
        _uow.Commit();

        return RedirectToAction("Index", "SubPlatform");
    }
}