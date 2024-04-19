using BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class AccountController : Controller
{
    private readonly IUserManager _userManager;
    private readonly UnitOfWork _uow;

    public AccountController(IUserManager userManager, UnitOfWork uow)
    {
        _userManager = userManager;
        _uow = uow;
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
        await _userManager.RegisterUser(model._userName, model._password,
            model._email, true, model._role);
        _uow.Commit();
        return RedirectToAction("Index", "Flow");
    }

    [Authorize]
    public async Task<ActionResult> Logout()
    {
        await _userManager.Logout();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    public async Task<ActionResult> Login(LoginViewModel lvm)
    {
        string response = await _userManager.Login(lvm._username, lvm._password);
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
                if (await _userManager.GetCurrentRoleAsync() == "Guide")
                {
                    return RedirectToAction("GuideControl", "UserFlow");
                }
                return RedirectToAction("Index", "Home");
        }
        
        return View(lvm);
        
    }
}