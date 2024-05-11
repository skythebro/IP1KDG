using Microsoft.AspNetCore.Mvc;
using Phygital.BL;

namespace Phygital.UI.Controllers.Api;

[ApiController]
[Route("/Api/[controller]")]
public class StylesController: Controller
{
    private readonly IPlatformsManager _platformsManager;
    
    public StylesController(IPlatformsManager platformsManager)
    {
        _platformsManager = platformsManager;
    }
    
    [HttpGet("{subplatformId}")]
    public IActionResult GetStyles(int subplatformId)
    {
        var styles = _platformsManager.GetPlatformStyleBySubPlatform(subplatformId);
        
        if (styles == null)
        {
            return NotFound();
        }

        return Ok(styles);
    }
    
    [HttpGet("SubplatformIdByTheme/{themeId}")]
    public IActionResult GetSubplatformIdByTheme(int themeId)
    {
        var subplatformId = _platformsManager.GetSubplatformIdByTheme(themeId);

        if (subplatformId == 0)
        {
            return NotFound();
        }

        return Ok(subplatformId);
    }

    [HttpGet("SubplatformIdBySubtheme/{subthemeId}")]
    public IActionResult GetSubplatformIdBySubtheme(int subthemeId)
    {
        var subplatformId = _platformsManager.GetSubplatformIdBySubtheme(subthemeId);

        if (subplatformId == 0)
        {
            return NotFound();
        }

        return Ok(subplatformId);
    }
    
    
}