using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Themes;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class ThemeController : Controller
{
    private readonly UnitOfWork _uow;
    private readonly IThemeManager _themeManager;
    private readonly IUsersManager _userManager;
    private readonly IPlatformsManager _platformsManager;

    public ThemeController(UnitOfWork uow, IThemeManager themeManager, IUsersManager userManager, IPlatformsManager platformsManager)
    {
        _uow = uow;
        _themeManager = themeManager;
        _userManager = userManager;
        _platformsManager = platformsManager;
    }
    
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Index()
    {
        var subPlatFormId = await _userManager.GetSubplatformByUser(User);
        var themes = _themeManager.GetAllThemes(subPlatFormId);
        return View(themes);
    }

    [Authorize(Roles = "Manager")]
    public IActionResult Add()
    {
        return View();
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    public async Task<IActionResult> Add(ThemeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        var subPlatFormId = await _userManager.GetSubplatformByUser(User);
        var subPlatform = _platformsManager.GetSubPlatform(subPlatFormId);
        
        Theme theme = new Theme(model.Name, model.Description, false, subPlatform);
    
        var existingTheme = await _themeManager.GetThemeByName(theme.Name, subPlatFormId);
        if (existingTheme != null)
        {
            ModelState.AddModelError("", "A theme with the same name already exists.");
            return View(model);
        }
    
        _uow.BeginTransaction();
        await _themeManager.AddTheme(theme);
        _uow.Commit();

        return RedirectToAction("index", "Theme");
    }

    [Authorize(Roles = "Manager")]
    [HttpGet]
    public IActionResult Update(int id)
    {
        Theme theme = _themeManager.GetTheme(id);


        if (theme == null)
        {
            return NotFound();
        }

        EditThemeViewModel model = new EditThemeViewModel
        {
            Id = theme.Id,
            Name = theme.Name,
            Description = theme.Description
        };

        // Pass the model to the view
        return View(model);
    }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        public async Task<IActionResult> Update(EditThemeViewModel model)
        {
            var subPlatFormId = await _userManager.GetSubplatformByUser(User);
            var existingTheme = _themeManager.GetThemeByName(model.Name, subPlatFormId);
            if (existingTheme != null && existingTheme.Id != model.Id)
            {
                ModelState.AddModelError("", "A theme with the same name already exists.");
            }
            
            if (!ModelState.IsValid)
            {
                // Convert the retrieved theme to EditThemeViewModel
                EditThemeViewModel returnModel = new EditThemeViewModel
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description
                };

                // Return the view with the model containing potential model-level errors
                return View(returnModel);
            }
            
            if (ModelState.IsValid)
            {
                Theme theme = new Theme
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description
                };

                _uow.BeginTransaction();
                _themeManager.ChangeTheme(theme);
                _uow.Commit();
                
                return RedirectToAction("Index", "Theme");
            }

            return View(model);
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            _uow.BeginTransaction();
            _themeManager.DeleteTheme(id);
            _uow.Commit();

            return RedirectToAction("Index", "Theme");
        }
        
        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Route("Theme/UpdateState")]
        public IActionResult UpdateState([FromBody]ThemeStateUpdateModelView model)
        {
            var theme = _themeManager.GetTheme(model.Id);
            if (theme == null)
            {
                return NotFound();
            }

            theme.State = model.State;
            _themeManager.ChangeTheme(theme);

            return Ok();
        }
}