using BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using UI.MVC.Models;

namespace UI.MVC.Controllers;

public class AccountController: Controller
{

    private readonly IUserManager _userManager;
    
    public AccountController(IUserManager userManager)
    {
        _userManager = userManager;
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
        
        await _userManager.RegisterUser(model._userName, model._password,
            model._email, true, model._role);
        
        return RedirectToAction("Index", "Flow");
    }
}