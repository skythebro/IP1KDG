using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Posts;

namespace Phygital.UI.Controllers;

public class UserController : Controller
{
    private readonly IThemeManager _themeManager;

    public UserController(IThemeManager themeManager)
    {
        _themeManager = themeManager;
    }


    public async Task<IActionResult> AllSubThemes()
    {
        var subthemes = await _themeManager.GetAllSubThemes();
        return View(subthemes);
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

        await _themeManager.AddReaction(reactionPost);
        return RedirectToAction("SubTheme", new { id });
    }
}