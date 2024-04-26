
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.UI.Models.Dto;

namespace Phygital.UI.Controllers.Api;

[ApiController]
[Route("/Api/[controller]")]
public class ThemesController : ControllerBase
{
    private readonly IThemeManager _themeManager;
    
    public ThemesController(IThemeManager themeManager)
    {
        _themeManager = themeManager;
    }
    
    [HttpGet]
    public ActionResult<IEnumerable<ThemeDto>> GetAllThemes()
    {
        var themes = _themeManager.GetAllThemes();
        if (themes == null)
        {
            return NotFound();
        }

        return Ok(themes.Select(theme => new ThemeDto()
        {
            Id = theme._id,
            Name = theme._name
        }));
    }
}