using System.Web;
using BL;
using Domain.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class AccountController : Controller
{

    private readonly IUsersManager _customUsersManager;
    private readonly UnitOfWork _uow;
    private readonly IEmailSender _emailSender;
    private readonly UserManager<Account> _userManager;
    private readonly IDataProtectionProvider _dataProtection;
    
    public AccountController(IUsersManager customUsersManager, UnitOfWork uow, IEmailSender emailSender, UserManager<Account> userManager, IDataProtectionProvider dataProtection)
    {
        _customUsersManager = customUsersManager;
        _uow = uow;
        _emailSender = emailSender;
        _userManager = userManager;
        _dataProtection = dataProtection;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _uow.BeginTransaction();
        await _customUsersManager.RegisterUser(model._userName, model._password,
            model._email, model._role);
        _uow.Commit();

        var account = await _userManager.FindByEmailAsync(model._email);
        
        var accountId = account.Id;
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(account);
        var combinedToken = $"{token}:{accountId}";
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var verificationPath = "/Account/confirmation"; // Update the path accordingly
        var verificationUrl = $"{baseUrl}{verificationPath}?token={HttpUtility.UrlEncode(combinedToken)}";

        
        await _emailSender.SendEmailAsync(model._email, "Verify email",$"Please verify your email {verificationUrl}");
        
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
    public async Task<ActionResult> Login(LoginViewModel lvm)
    {
        string response = await _customUsersManager.Login(lvm._username, lvm._password);
        switch (response)
        {
            case "Gebruikersnaam bestaat niet":
                ModelState.AddModelError("", "Gebruikersnaam bestaat niet.");
                Console.WriteLine("Gebruikersnaam bestaat niet");
                return View(lvm);
            case "Foutief wachtwoord":
                ModelState.AddModelError("", "Foutief wachtwoord.");
                Console.WriteLine("Foutief wachtwoord");
                return View(lvm);
            case "Login mislukt":
                ModelState.AddModelError("", "Login mislukt.");
                Console.WriteLine("Login mislukt");
                return View(lvm);
            case "Success":
                if (await _customUsersManager.GetCurrentRoleAsync() == "Guide")
                {
                    return RedirectToAction("GuideSelect", "UserFlow");
                }
                return RedirectToAction("Index", "Home");
        }
        
        return View(lvm);
        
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
    public async Task<IActionResult> Confirmation(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            // Handle invalid or missing token
            return BadRequest("Invalid verification token");
        }

        var parts = token.Split(':');
        if (parts.Length != 2)
        {
            // Handle invalid token format
            return BadRequest("Invalid verification token format");
        }

        var verificationToken = parts[0];
        var userId = parts[1];

// Find the user using the extracted user ID
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            // Handle user not found
            return NotFound("User not found");
        }

// Verify the user's email address using the token
        var result = await _userManager.ConfirmEmailAsync(user, verificationToken);
        if (result.Succeeded)
        {
            // Update account status
            user._verified = true;
            var updateResult = await _userManager.UpdateAsync(user);
            if (updateResult.Succeeded)
            {
                // Account successfully verified
                return RedirectToAction("Index", "UserFlow");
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
            return BadRequest("User doesn't exist");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var link = Url.Action("ResetPassword", "Account", new {token, email = user.Email}, Request.Scheme);

        await _emailSender.SendEmailAsync(user._email, "Reset jouw wachtwoord", link);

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
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return BadRequest("User doesn't exist");
        }

        user._password = model.Password;
        
        
        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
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

}