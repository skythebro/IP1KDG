using BL;
using Domain.Projects;
using Domain.Themes;
using Microsoft.AspNetCore.Mvc;

namespace UI.MVC.Controllers
{
    public class SubthemeController : Controller
    {
        private readonly IFlowManager _context;
        private readonly UnitOfWork _uow;
        private readonly IThemeManager _themeManager;
    
        public SubthemeController(IFlowManager context, UnitOfWork uow, IThemeManager themeManager)
        {
            _context = context;
            _uow = uow;
            _themeManager = themeManager;
        }

        public Task<IActionResult> Index()
        {
            var subThemes = _themeManager.GetAllSubThemes();
            return Task.FromResult<IActionResult>(View(subThemes));
        }
        public Task<IActionResult> CreateSubtheme()
        {
           return Task.FromResult<IActionResult>(View());
        }
        [HttpPost]
        public IActionResult CreateSubtheme(CreateSubthemeViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                var theme = _themeManager.GetTheme(model.ThemeId);
                
                SubTheme subtheme = new SubTheme
                {
                    _name = model.Name,
                    _description = model.Description,
                    _content = model.Content,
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
                Id = subtheme._id,
                Name = subtheme._name,
                Description = subtheme._description,
                Content = subtheme._content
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
                    _id = model.Id,
                    _name = model.Name,
                    _description = model.Description,
                    _content = model.Content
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
