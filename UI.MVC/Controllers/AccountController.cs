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

public class AccountController: Controller
{

    private readonly IUsersManager _usersesManager;
    private readonly UnitOfWork _uow;
    private readonly IEmailSender _emailSender;
    private readonly UserManager<Account> _userManager;
    private readonly IDataProtectionProvider _dataProtection;
    
    public AccountController(IUsersManager usersesManager, UnitOfWork uow, IEmailSender emailSender, UserManager<Account> userManager, IDataProtectionProvider dataProtection)
    {
        _usersesManager = usersesManager;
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
        await _usersesManager.RegisterUser(model._userName, model._password,
            model._email, false, model._role);
        _uow.Commit();

        var user = new Account{ UserName = model._email, Email = model._email };
        
        var userId = user.Id; // Assuming user.Id is the user's unique identifier
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var combinedToken = $"{token}:{userId}";
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var verificationPath = "/Account/confirmation"; // Update the path accordingly
        var verificationUrl = $"{baseUrl}{verificationPath}?token={HttpUtility.UrlEncode(combinedToken)}";

        
        await _emailSender.SendEmailAsync(model._email, "Verify email",$"Please verify your email {verificationUrl}");
        
        return RedirectToAction("EmailVerification", "Account");
    }

    [Authorize]
    public async Task<ActionResult> Logout()
    {
        await _usersesManager.Logout();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }
    
    
    [HttpPost]
    public async Task<ActionResult> Login(LoginViewModel lvm)
    {
        await _usersesManager.Login(lvm._username, lvm._password);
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
                return View();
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

    
}