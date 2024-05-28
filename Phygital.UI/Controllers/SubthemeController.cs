using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers
{
    public class SubthemeController : Controller
    {
        private readonly UnitOfWork _uow;
        private readonly IThemeManager _themeManager;
        private readonly IUsersManager _usersManager;
        private readonly UserManager<IdentityUser> _userManager;

        public SubthemeController(UnitOfWork uow, IThemeManager themeManager, IUsersManager usersManager, UserManager<IdentityUser> userManager)
        {
            _uow = uow;
            _themeManager = themeManager;
            _usersManager = usersManager;
            _userManager = userManager;
        }
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Index()
        {
            var platformId = await _usersManager.GetSubplatformByUser(User);
            var subThemes = await _themeManager.GetSubThemesByUserPlatformId(platformId);
            return View(subThemes);
        }

        [Authorize(Roles = "Manager")]
        public IActionResult CreateSubtheme()
        {
            return View();
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        public IActionResult CreateSubtheme(CreateSubthemeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var theme = _themeManager.GetTheme(model.ThemeId);

            SubTheme subtheme = new SubTheme
            {
                Name = model.Name,
                Description = model.Description,
                Content = model.Content,
                Theme = theme
            };
            _uow.BeginTransaction();
            _themeManager.AddSubTheme(subtheme);
            _uow.Commit();
            return RedirectToAction("Index", "Subtheme");
        }

        [Authorize(Roles = "Manager")]
        [HttpGet]
        public IActionResult EditSubtheme(int id)
        {
            SubTheme subtheme = _themeManager.GetSubTheme(id);

            if (subtheme == null)
            {
                return NotFound();
            }

            EditSubthemeViewModel model = new EditSubthemeViewModel
            {
                Id = subtheme.Id,
                Name = subtheme.Name,
                Description = subtheme.Description,
                Content = subtheme.Content,
                ThemeId = subtheme.ThemeId
            };
            return View(model);
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        public IActionResult EditSubtheme(EditSubthemeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SubTheme subtheme = new SubTheme
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Content = model.Content,
                ThemeId = model.ThemeId
            };

            _uow.BeginTransaction();
            _themeManager.ChangeSubTheme(subtheme);
            _uow.Commit();
            return RedirectToAction("Index", "Subtheme");
        }

        
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteSubtheme(int id)
        {
            SubTheme subtheme = _themeManager.GetSubTheme(id);

            _uow.BeginTransaction();
            _themeManager.DeleteSubTheme(subtheme);
            _uow.Commit();

            return RedirectToAction("Index", "Subtheme");
        }

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> EditGuidesForSubtheme(int id)
        {
            var subTheme = _themeManager.GetSubTheme(id);

            var loggedInUser = await _userManager.GetUserAsync(User) as Manager;

            var allNotLinkedGuides = _usersManager.GetGuidesNotLinkedToSubplatform(loggedInUser!.SubPlatformId, id);
            var allLinkedGuides = _usersManager.GetGuidesLinkedToSubplatform(loggedInUser.SubPlatformId, id);

            var viewModel = new SubThemeGuideViewModel
            {
                SubThemeId = id,
                SubTheme = subTheme,
                AllNotLinkedGuides = allNotLinkedGuides,
                AlreadyLinkedGuides = allLinkedGuides
            };

            return View(viewModel);
        }
        
        [Authorize(Roles = "Manager")]
        [HttpPost]
        public IActionResult LinkGuide(SubThemeGuideViewModel model)
        {
            if (ModelState.IsValid)
            {
                _uow.BeginTransaction();
                _usersManager.LinkGuideToSubTheme(model.GuideId, model.SubThemeId);
                _uow.Commit();
                return RedirectToAction("EditGuidesForSubtheme", new {id = model.SubThemeId});
            }

            return RedirectToAction("EditGuidesForSubtheme", model.SubThemeId);
        }

        [Authorize(Roles = "Manager")]
        public IActionResult UnlinkGuide(int subthemeId, string guideId)
        {
            _uow.BeginTransaction();
            _usersManager.UnlinkGuideToSubTheme(guideId, subthemeId);
            _uow.Commit();
            return RedirectToAction("EditGuidesForSubtheme", new { id = subthemeId});
    }
    }
}