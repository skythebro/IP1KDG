using Microsoft.AspNetCore.Mvc;
using Phygital.BL;

namespace Phygital.UI.Controllers.Api
{
    [ApiController]
    [Route("/Api/[controller]")]
    public class SubplatformsController : Controller
    {
        private readonly IPlatformsManager _platformsManager;
        
        public SubplatformsController(IPlatformsManager platformsManager)
        {
            _platformsManager = platformsManager;
        }
        
        [HttpGet("{subplatformId}")]
        public IActionResult GetSubplatform(int subplatformId)
        {
            var subplatform = _platformsManager.GetSubPlatform(subplatformId);
            
            if (subplatform == null)
            {
                return NotFound();
            }

            return Ok(subplatform);
        }
    }
}