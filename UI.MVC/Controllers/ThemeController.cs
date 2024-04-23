using BL;
using DAL;
using Domain.Themes;
using Microsoft.AspNetCore.Mvc;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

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
    public IActionResult Add(ThemeViewModel model)
    {
        Theme theme = new Theme(model.Name, model.Description, false);
        
        _uow.BeginTransaction();
        _themeManager.AddTheme(theme);
        _uow.Commit();

        return View("Index");
    }
}