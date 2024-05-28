using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Posts;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class UserController : Controller
{
    private readonly IThemeManager _themeManager;
    private readonly IUsersManager _usersManager;
    private readonly IPlatformsManager _platformsManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IFlowManager _flowManager;
    private readonly IParticipationManager _participationManager;
    private readonly UnitOfWork _uow;

    public UserController(IThemeManager themeManager, UnitOfWork uow, IUsersManager usersManager,
        IPlatformsManager platformsManager, IFlowManager flowManager, UserManager<IdentityUser> userManager, IParticipationManager participationManager)
    {
        _themeManager = themeManager;
        _uow = uow;
        _usersManager = usersManager;
        _platformsManager = platformsManager;
        _userManager = userManager;
        _participationManager = participationManager;
        _flowManager = flowManager;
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

        var subthemes = await _themeManager.GetSubThemesByUserPlatformId(platformId);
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
    public async Task<IActionResult> AddReaction(int id, bool isIdea, string reaction, IFormFile image)
    {
        string imageUrl = null;

        if (image != null)
        {
            // Validate file size (5MB for example)
            if (image.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("image", "The file size can't exceed 5MB.");
                return RedirectToAction("SubTheme", new { id }); // Redirect back to the SubTheme page
            }

            // Validate file type
            var supportedTypes = new[] { "jpg", "jpeg", "png", "gif" };
            var fileExt = Path.GetExtension(image.FileName).Substring(1);
            if (!supportedTypes.Contains(fileExt))
            {
                ModelState.AddModelError("image", "Invalid file type. Only the following types are allowed: " + string.Join(", ", supportedTypes));
                return RedirectToAction("SubTheme", new { id }); // Redirect back to the SubTheme page
            }

            if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images")))
            {
                Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images"));
            }
            
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", image.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            imageUrl = "/images/" + image.FileName;
        }

        ReactionPost reactionPost = new ReactionPost
        {
            SubThemeId = id,
            Content = reaction,
            Date = DateTime.Now,
            IsIdea = isIdea,
            UserName = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous",
            ImageUrl = imageUrl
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
    [HttpGet]
    public async Task<IActionResult> FlowChart(int? flowId)
    {
        var subplatformId = await _usersManager.GetSubplatformByUser(User);
        var allParticipations = _flowManager.GetAllParticipationsBySubplatform(subplatformId);
        if (flowId.HasValue)
        {
            allParticipations = allParticipations.Where(p => p.FlowId == flowId.Value).ToList();
        }

        var totalParticipants = _participationManager.GetTotalParticipants(allParticipations);
        var participantsPerFlow = _participationManager.GetParticipantsPerFlow(allParticipations);
        

        var viewModel = new FlowChartViewModel
        {
            TotalParticipants = totalParticipants,
            ParticipantsPerFlow = participantsPerFlow
        };
        var allFlows = _flowManager.GetAllFlowsBySubplatform(subplatformId);
        ViewBag.Flows = allFlows;

        return View(viewModel);
    }
}