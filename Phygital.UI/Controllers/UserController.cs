using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Posts;

namespace Phygital.UI.Controllers;

public class UserController : Controller
{
    private readonly IThemeManager _themeManager;
    private readonly UnitOfWork _uow;

    public UserController(IThemeManager themeManager, UnitOfWork uow)
    {
        _themeManager = themeManager;
        _uow = uow;
    }


    public async Task<IActionResult> AllSubThemes()
    {
        var subthemes = await _themeManager.GetAllSubThemes();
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
}