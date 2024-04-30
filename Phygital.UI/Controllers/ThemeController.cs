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
        return View();
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(ThemeViewModel model)
    {
        Theme theme = new Theme(model.Name, model.Description, false);
        
        _uow.BeginTransaction();
        await _themeManager.AddTheme(theme);
        _uow.Commit();

        return View("Index");
    }
}