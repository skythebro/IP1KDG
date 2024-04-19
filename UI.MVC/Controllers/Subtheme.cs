using BL;
using Microsoft.AspNetCore.Mvc;

namespace UI.MVC.Controllers
{
    public class SubthemeController : Controller
    {
        private readonly IFlowManager _context;
    
        public SubthemeController(IFlowManager context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var subThemes = _context.GetAllSubThemes();
            return View(subThemes);
        }
    }
}