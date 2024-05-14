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

        public async Task<IActionResult> Index()
        {
            var platformId = await _usersManager.GetSubplatformByUser(User);
            var subThemes = await _themeManager.GetAllSubThemes(platformId);
            return View(subThemes);
        }
        public IActionResult CreateSubtheme()
        {
            return View();
        }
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
        
        [HttpGet]
        public IActionResult EditSubtheme(int id)
        {
            // Fetch the subtheme with the given ID from your database
            SubTheme subtheme = _themeManager.GetSubTheme(id);

            // If the subtheme is not found, return a 404 Not Found error
            if (subtheme == null)
            {
                return NotFound();
            }

            // Map the SubTheme to the EditSubthemeViewModel
            EditSubthemeViewModel model = new EditSubthemeViewModel
            {
                Id = subtheme.Id,
                Name = subtheme.Name,
                Description = subtheme.Description,
                Content = subtheme.Content,
                ThemeId = subtheme.ThemeId
            };

            // Pass the model to the view
            return View(model);
        }

        [HttpPost]
        public IActionResult EditSubtheme(EditSubthemeViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Map the EditSubthemeViewModel back to a SubTheme
                SubTheme subtheme = new SubTheme
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description,
                    Content = model.Content,
                    ThemeId = model.ThemeId
                };

                // Update the subtheme in your database
                _uow.BeginTransaction();
                _themeManager.ChangeSubTheme(subtheme);
                _uow.Commit();
                // Redirect the user to the Index action in the Subtheme controller
                return RedirectToAction("Index", "Subtheme");
            }

            // If the model is not valid, return the user to the EditSubtheme view
            return View(model);
        }
        [HttpDelete]
        public IActionResult DeleteSubtheme(int id)
        {
            // Fetch the subtheme with the given ID from your database
            SubTheme subtheme = _themeManager.GetSubTheme(id);

            // Delete the subtheme from your database
            _uow.BeginTransaction();
            _themeManager.DeleteSubTheme(subtheme);
            _uow.Commit();

            // Redirect the user to the Index action in the Subtheme controller
            return RedirectToAction("Index", "Subtheme");
        }
    }
}
