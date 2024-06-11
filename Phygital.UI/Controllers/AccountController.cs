using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Phygital.BL;
using Phygital.Domain.Users;
using Phygital.UI.Models;

namespace Phygital.UI.Controllers;

public class AccountController : Controller
{
    private const string ErrorMessageKey = "ErrorMessage";
    private readonly IUsersManager _customUsersManager;
    private readonly UnitOfWork _uow;
    private readonly IEmailSender _emailSender;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IPlatformsManager _platformsManager;
    private readonly ITokenService _tokenService;

    public AccountController(IUsersManager customUsersManager, UnitOfWork uow, IEmailSender emailSender,
        UserManager<IdentityUser> userManager, IPlatformsManager platformsManager, ITokenService tokenService)
    {
        _customUsersManager = customUsersManager;
        _uow = uow;
        _emailSender = emailSender;
        _userManager = userManager;
        _platformsManager = platformsManager;
        _tokenService = tokenService;
    }

    public IActionResult Register()
    {
        var subPlatforms = _platformsManager.GetAllSubPlatforms();
        ViewBag.SubPlatforms = new SelectList(subPlatforms, "Id", "Name");
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userByEmail = await _userManager.FindByEmailAsync(model.Email);
        var userByUsername = await _userManager.FindByNameAsync(model.UserName);

        if (userByUsername != null)
        {
            TempData[ErrorMessageKey] = "Username already exists";
            return View("Register", new RegisterViewModel());
        }

        if (userByEmail != null)
        {
            TempData[ErrorMessageKey] = "Email already exists";
            return View("Register", new RegisterViewModel());
        }

        var platform = _platformsManager.GetSubPlatform(model.SubPlatformId);

        _uow.BeginTransaction();
        await _customUsersManager.RegisterUser(model.UserName, model.Password,
            model.Email, "User", platform);
        _uow.Commit();

        var account = await _userManager.FindByEmailAsync(model.Email);

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(account!);
        var verificationLink = Url.Action("Confirmation", "Account",
            new { email = account.Email, token }, protocol: HttpContext.Request.Scheme);

        await _emailSender.SendEmailAsync(model.Email, "Verifieer email",
            $"Gelieve uw nieuwe account te verifiëren door op onderstaand link te klikken." +
            $"<br><a href='{verificationLink}'>{verificationLink}</a>" +
            $"<br>Indien de link niet werkt, kopieer en plak deze in uw browser.");


        return RedirectToAction("EmailVerification", "Account");
    }

    [Authorize]
    public async Task<ActionResult> Logout()
    {
        await _customUsersManager.Logout();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    public async Task<ActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _customUsersManager.Login(model.Inlog, model.Password);

        if (result != "")
        {
            TempData[ErrorMessageKey] = result;
            return View("Login", new LoginViewModel());
        }

        if (await _customUsersManager.GetCurrentRoleAsync() == "Guide")
        {
            return RedirectToAction("GuideSelect", "UserFlow");
        }
        else if (await _customUsersManager.GetCurrentRoleAsync() == "PlatformManager")
        {
            return RedirectToAction("PlatformManagerIndex", "Account");
        }

        return RedirectToAction("Index", "Home");
    }

    public IActionResult EmailVerification()
    {
        return View();
    }

    public IActionResult Confirmation()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(string email, string token)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
        {
            // Handle invalid or missing email or token
            return BadRequest("Invalid email or verification token");
        }

        // Find the user using the email address
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            // Handle user not found
            return NotFound("User not found");
        }

        // Verify the user's email address using the token
        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (result.Succeeded)
        {
            // Update account status
            _uow.BeginTransaction();
            var updateResult = await _userManager.UpdateAsync(user);
            _uow.Commit();

            if (updateResult.Succeeded)
            {
                // Account successfully verified
                return View("Confirmation");
            }
            else
            {
                // Handle account update failure
                return BadRequest("Failed to update account status");
            }
        }
        else
        {
            // Handle account verification failure
            return BadRequest("Failed to verify email");
        }
    }


    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            TempData[ErrorMessageKey] = "Email is not connected to an account";
            return View("ForgotPassword");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var link = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);

        await _emailSender.SendEmailAsync(user.Email!, "Reset uw wachtwoord",
            $"Gelieve op onderstaande link te klikken om uw wachtwoord te veranderen." +
            $"<br><a href='{link}'>{link}</a>" +
            $"<br>Indien de link niet werkt, kopieer en plak deze in uw browser.");


        return RedirectToAction("Login");
    }

    public IActionResult ResetPassword(string email, string token)
    {
        var model = new ResetPwdViewModel { Token = token, Email = email };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPwdViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return BadRequest("User doesn't exist");
        }

        _uow.BeginTransaction();
        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        _uow.Commit();

        if (!result.Succeeded)
        {
            return BadRequest("Failed to reset password");
        }


        return RedirectToAction("ResetPwdConfirmation");
    }

    public IActionResult ResetPwdConfirmation()
    {
        return View();
    }

    //platform manager
    [Authorize(Roles = "PlatformManager")]
    public IActionResult PlatformManagerIndex()
    {
        var managers = _userManager.GetUsersInRoleAsync("Manager").Result;
        var managerObjects = managers.Cast<Manager>();
        return View(managerObjects);
    }

    [Authorize(Roles = "PlatformManager, Manager")]
    public IActionResult PlatformManagerAdd()
    {
        var subPlatforms = _platformsManager.GetAllSubPlatforms();
        ViewBag.SubPlatforms = new SelectList(subPlatforms, "Id", "Name");

        return View();
    }

    [Authorize(Roles = "PlatformManager, Manager")]
    [HttpPost]
    public async Task<IActionResult> PlatformManagerAdd(NewManagerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userByEmail = await _userManager.FindByEmailAsync(model.Mail);
        var userByUsername = await _userManager.FindByNameAsync(model.Name);

        if (userByUsername != null)
        {
            TempData[ErrorMessageKey] = "Username already exists";
            return View("PlatformManagerAdd", new NewManagerViewModel());
        }

        if (userByEmail != null)
        {
            TempData[ErrorMessageKey] = "Email already exists";
            return View("PlatformManagerAdd", new NewManagerViewModel());
        }

        var token = Guid.NewGuid().ToString();

        _tokenService.SaveToken(model.Mail, token);

        int subplatformId = User.IsInRole("Manager") 
            ? await _customUsersManager.GetSubplatformByUser(User) 
            : model.SubPlatformId;

        var link = Url.Action("ManagerAdd", "Account",
            new
            {
                email = model.Mail, name = model.Name, role = model.Role, subplatformid = subplatformId,
                token
            }, Request.Scheme);

        await _emailSender.SendEmailAsync(model.Mail!, "Maak je account aan",
            $"Beste {model.Name}" +
            $"<br>Uw account is aangemaakt, maar er moeten nog een paar stappen gebeuren voor U deze kan gebruiken." +
            $"<br>Klik op onderstaande link om de info van uw account te vervolledigen en deze gebruiksklaar te maken." +
            $"<br><a href='{link}'>{link}</a>" +
            $"<br>Indien de link niet werkt, kopieer en plak deze in uw browser.");
        
        if (User.IsInRole("Manager"))
        {
            return RedirectToAction("ManagerIndex", "Account");
        }

        return RedirectToAction("PlatformManagerIndex", "Account");
    }

    //manager
    public async Task<IActionResult> ManagerAdd(string name, string email, string role, int subplatformId, string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return BadRequest("Invalid token.");
        }

        var isValidToken = await _tokenService.ValidateTokenAsync(email, token);
        if (!isValidToken)
        {
            return Unauthorized("Invalid or expired token.");
        }

        var model = new ManagerViewModel() { Name = name, Mail = email, Role = role, SubPlatformId = subplatformId };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ManagerAdd(ManagerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userByUsername = await _userManager.FindByNameAsync(model.Name);

        if (userByUsername != null)
        {
            TempData[ErrorMessageKey] = "Username already exists";
            return View("ManagerAdd", model);
        }

        var platform = _platformsManager.GetSubPlatform(model.SubPlatformId);

        _uow.BeginTransaction();
        await _customUsersManager.RegisterUser(model.Name, model.Password,
            model.Mail, model.Role, platform);
        _uow.Commit();
        return RedirectToAction("Index", "Home");
    }

    //guides
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> ManagerIndex()
    {
        var guides = await _userManager.GetUsersInRoleAsync("Guide");
        return View(guides);
    }
    
    [Authorize(Roles = "PlatformManager, Manager")]
    [HttpPost]
    public async Task<IActionResult> DeleteManagerOrGuide(string id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var userToDelete = await _userManager.FindByIdAsync(id);

        if (User.IsInRole("Manager"))
        {
            var currentManager = currentUser as Manager;
            int? accountToDeleteSubPlatformId = null;

            if (userToDelete is Guide)
            {
                var accountToDelete = userToDelete as Guide;
                accountToDeleteSubPlatformId = accountToDelete.SubPlatformId;
                
            }

            if (currentManager != null && currentManager.SubPlatformId != accountToDeleteSubPlatformId)
            {
                return Unauthorized();
            }
        }

        _uow.BeginTransaction();
        _customUsersManager.RemoveGuideSubThemes(id);
        if (userToDelete != null) await _userManager.DeleteAsync(userToDelete);
        _uow.Commit();

        if (User.IsInRole("PlatformManager"))
        {
            return RedirectToAction("PlatformManagerIndex");
        }

        return RedirectToAction("ManagerIndex");
    }
}