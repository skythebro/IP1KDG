using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using Phygital.Domain.Themes;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers
{
    public class SubthemeController : Controller
    {
        private readonly UnitOfWork _uow;
        private readonly IThemeManager _themeManager;
        private readonly IUsersManager _usersManager;
    
        public SubthemeController(UnitOfWork uow, IThemeManager themeManager, IUsersManager usersManager)
        {
            _uow = uow;
            _themeManager = themeManager;
            _usersManager = usersManager;
        }

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Index()
        {
            var platformId = await _usersManager.GetSubplatformByUser(User);
            var subThemes = await _themeManager.GetAllSubThemes(platformId);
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
            if (ModelState.IsValid)
            {
                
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
            return View(model);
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
            if (ModelState.IsValid)
            {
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

            return View(model);
        }
        
        [Authorize(Roles = "Manager")]
        [HttpDelete]
        public IActionResult DeleteSubtheme(int id)
        {
            SubTheme subtheme = _themeManager.GetSubTheme(id);

            _uow.BeginTransaction();
            _themeManager.DeleteSubTheme(subtheme);
            _uow.Commit();

            return RedirectToAction("Index", "Subtheme");
        }
    }
}
