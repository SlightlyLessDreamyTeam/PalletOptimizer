using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.ViewModels;

namespace PackMan.Controllers;

[AllowAnonymous]
public class LoginController : Controller {

  private readonly SignInManager<AppUser> _signInManager;

  public LoginController(SignInManager<AppUser> signInManager) {
    _signInManager = signInManager;
  }

  [HttpGet]
  public IActionResult Login() {
    if (User.Identity?.IsAuthenticated == true) {
      return RedirectToAction("Orders", "Orders");
    }

    return View(new LoginViewModel());
  }

  [HttpPost]
  public async Task<IActionResult> Login(LoginViewModel model) {
    if (!ModelState.IsValid) {
      return View(model);
    }

    var result = await _signInManager.PasswordSignInAsync(
      model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

    if (result.Succeeded) {
      return RedirectToAction("Orders", "Orders");
    }

    if (result.IsLockedOut) {
      ModelState.AddModelError(string.Empty, "For mange forsøg. Prøv igen om 5 minutter.");
      return View(model);
    }

    ModelState.AddModelError(string.Empty, "Forkert e-mail eller adgangskode");
    return View(model);
  }

  [HttpPost]
  public async Task<IActionResult> Logout() {
    await _signInManager.SignOutAsync();
    return RedirectToAction("Login", "Login");
  }
}
