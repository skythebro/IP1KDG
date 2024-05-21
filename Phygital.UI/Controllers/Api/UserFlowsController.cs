using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Phygital.BL;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Phygital.UI.Controllers.Api
{
    [ApiController]
    [Route("/Api/[controller]")]
    public class UserFlowsController : Controller
    {
        private readonly IFlowManager _flowManager;
        private readonly UserManager<IdentityUser> _userManager;

        public UserFlowsController(IFlowManager flowManager, UserManager<IdentityUser> userManager)
        {
            _flowManager = flowManager;
            _userManager = userManager;
        }

        [HttpGet("IsEmailLinked")]
        public async Task<bool> IsEmailLinked(int subThemeId)
        {
            string email = null;
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                email = await _userManager.GetEmailAsync(user);
            }

            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            bool isLinked = _flowManager.CheckParticipantEmail(email, subThemeId);
            return isLinked;
        }
    }
}