using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Posts;

namespace Phygital.UI.Controllers;

public class UserController : Controller
{
    private readonly IThemeManager _themeManager;
    private readonly IUsersManager _usersManager;
    private readonly IPlatformsManager _platformsManager;
    private readonly UnitOfWork _uow;

    public UserController(IThemeManager themeManager, UnitOfWork uow, IUsersManager usersManager,
        IPlatformsManager platformsManager)
    {
        _themeManager = themeManager;
        _uow = uow;
        _usersManager = usersManager;
        _platformsManager = platformsManager;
    }


    [HttpGet]
    public async Task<IActionResult> AllSubThemes(int id, int subthemeId = 0)
    {
        int platformId;

        switch (id)
        {
            case -1 when subthemeId != 0:
            {
                var subtheme = _themeManager.GetSubTheme(subthemeId);
                var theme = _themeManager.GetTheme(subtheme.ThemeId);
                var subplatform = _platformsManager.GetSubPlatform(theme.SubPlatformId);
                platformId = subplatform.Id;
                break;
            }
            case 0:
                platformId = await _usersManager.GetSubplatformByUser(User);
                break;
            default:
                platformId = id;
                break;
        }

        var subthemes = await _themeManager.GetAllSubThemes(platformId);
        var groupedSubTheme = subthemes.GroupBy(st => st.Theme.Name).ToList();
        return View(groupedSubTheme);
    }

    [HttpGet]
    public IActionResult SubTheme(int id)
    {
        var subtheme = _themeManager.GetSubTheme(id);
        return View(subtheme);
    }

    [HttpPost]
    public async Task<IActionResult> AddReaction(int id, bool isIdea, string reaction)
    {
        ReactionPost reactionPost = new ReactionPost
        {
            SubThemeId = id,
            Content = reaction,
            Date = DateTime.Now,
            IsIdea = isIdea,
            UserName = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous"
        };

        _uow.BeginTransaction();
        await _themeManager.AddReaction(reactionPost);
        _uow.Commit();

        return RedirectToAction("SubTheme", new { id });
    }

    public IActionResult AllSubPlatforms()
    {
        var subPlatforms = _platformsManager.GetAllSubPlatforms();
        return View(subPlatforms);
    }
}