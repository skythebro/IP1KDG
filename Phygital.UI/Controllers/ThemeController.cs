using Phygital.Domain.Themes;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class ThemeController : Controller
{
    private readonly UnitOfWork _uow;
    private readonly IThemeManager _themeManager;

    public ThemeController(UnitOfWork uow, IThemeManager themeManager)
    {
        _uow = uow;
        _themeManager = themeManager;
    }
    
    
    
    public IActionResult Index()
    {
        var themes = _themeManager.GetAllThemes();
        return View(themes);
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(ThemeViewModel model)
    {
        Theme theme = new Theme(model.Name, model.Description, false);
    
        var existingTheme = await _themeManager.GetThemeByName(theme.Name);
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

        [HttpPost]
        public IActionResult Update(EditThemeViewModel model)
        {
            var existingTheme = _themeManager.GetThemeByName(model.Name);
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
        public IActionResult Delete(int id)
        {
            _uow.BeginTransaction();
            _themeManager.DeleteTheme(id);
            _uow.Commit();

            return RedirectToAction("Index", "Theme");
        }
        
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