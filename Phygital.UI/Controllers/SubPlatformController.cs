using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Platforms;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class SubPlatformController : Controller
{
    private readonly IPlatformsManager _platformsManager;
    private readonly IUsersManager _usermanager;
    private readonly UnitOfWork _uow;

    public SubPlatformController(IPlatformsManager platformsManager, UnitOfWork uow, IUsersManager usermanager)
    {
        _platformsManager = platformsManager;
        _uow = uow;
        _usermanager = usermanager;
    }

    public IActionResult Index()
    {
        var subPlatforms = _platformsManager.GetAllSubPlatforms();
        return View(subPlatforms);
    }

    [Authorize(Roles = "PlatformManager")]
    public IActionResult Add()
    {
        return View();
    }
    
    [Authorize(Roles = "PlatformManager")]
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
    
    [Authorize(Roles = "PlatformManager")]
    [HttpDelete]
    public IActionResult Delete(int id)
    {
        _uow.BeginTransaction();
        _platformsManager.DeleteSubPlatform(id);
        _uow.Commit();

        return RedirectToAction("Index", "SubPlatform");
    }
    
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> EditStyle()
    {
        var subplatformId = await _usermanager.GetSubplatformByUser(User);
        var subPlatform = _platformsManager.GetSubPlatform(subplatformId);
        var platformStyle = _platformsManager.GetPlatformStyleBySubPlatform(subplatformId);
        var media = _platformsManager.GetMediaByPlatformStyle(subplatformId);


        var subPlatformStyle = new SubPlatformStyleViewModel();

        if (platformStyle != null)
        {
            subPlatformStyle.PrimaryColor = platformStyle.PrimaryColor;
            subPlatformStyle.SecondaryColor = platformStyle.SecondaryColor;
            subPlatformStyle.Font = platformStyle.Font;
            subPlatformStyle.ImageBase64 = media.Source;
        }
        else
        {
            subPlatformStyle.PrimaryColor = "#007BFF";
            subPlatformStyle.SecondaryColor = "#6C757D";
            subPlatformStyle.Font = "Arial";
        }

        subPlatformStyle.SubPlatformId = subPlatform.Id;

        return View(subPlatformStyle);
    }
    
    [Authorize(Roles = "Manager")]
    [HttpPost]
    public async Task<IActionResult> EditStyle(SubPlatformStyleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        var platformStyle = _platformsManager.GetPlatformStyleBySubPlatform(model.SubPlatformId);
        
            platformStyle.PrimaryColor = model.PrimaryColor;
            platformStyle.SecondaryColor = model.SecondaryColor;
            platformStyle.Font = model.Font;
            platformStyle.SubPlatformId = model.SubPlatformId;
        
            var subplarformId = await _usermanager.GetSubplatformByUser(User);
            var media = _platformsManager.GetMediaByPlatformStyle(subplarformId);
            
            if (model.Image != null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await model.Image.CopyToAsync(memoryStream);
                    media.Source = Convert.ToBase64String(memoryStream.ToArray());
                }
            }
            
        _uow.BeginTransaction();
        _platformsManager.ChangeStyle(platformStyle);
        _platformsManager.ChangeMedia(media);
        _uow.Commit();

        return RedirectToAction("Index", "Theme");
    }
}