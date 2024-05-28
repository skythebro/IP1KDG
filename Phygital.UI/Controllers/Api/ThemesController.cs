using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.UI.Models.Dto;

namespace Phygital.UI.Controllers.Api;

[ApiController]
[Route("/Api/[controller]")]
public class ThemesController : Controller
{
    private readonly IThemeManager _themeManager;
    private readonly IUsersManager _userManager;
    
    public ThemesController(IThemeManager themeManager, IUsersManager userManager)
    {
        _themeManager = themeManager;
        _userManager = userManager;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ThemeDto>>> GetAllThemesBySubplatformUser()
    {
        var subPlatFormId = await _userManager.GetSubplatformByUser(User);
        var themes = _themeManager.GetThemesBySubPlatform(subPlatFormId);
        if (themes == null)
        {
            return NotFound();
        }

        return Ok(themes.Select(theme => new ThemeDto()
        {
            Id = theme.Id,
            Name = theme.Name
        }));
    }
}