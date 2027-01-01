using TA_sem3.Data;
using TA_sem3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace TA_sem3.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly UserManager<IdentityUser> _users;

    public AccountController(SignInManager<IdentityUser> signIn, UserManager<IdentityUser> users)
    {
        _signIn = signIn;
        _users = users;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectByRole();

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe = false, string? returnUrl = null)
    {
        email = (email ?? "").Trim();
        var result = await _signIn.PasswordSignInAsync(email, password ?? "", rememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);

            var user = await _users.FindByNameAsync(email);
            return user != null && await _users.IsInRoleAsync(user, SeedData.AdminRole)
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        ViewData["Email"] = email;
        ViewData["Error"] = result.IsLockedOut
            ? "Terlalu banyak percobaan gagal. Coba lagi beberapa menit lagi."
            : "Email atau kata sandi salah.";
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectByRole();
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await _users.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(model);
        }

        // Akun baru selalu role User, admin ditentukan oleh admin
        await _users.AddToRoleAsync(user, SeedData.UserRole);
        await _signIn.SignInAsync(user, isPersistent: false);

        TempData["Success"] = "Akun berhasil dibuat. Selamat menjelajah!";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    private IActionResult RedirectByRole() => User.IsInRole(SeedData.AdminRole)
        ? RedirectToAction("Dashboard", "Admin")
        : RedirectToAction("Index", "Home");
}
