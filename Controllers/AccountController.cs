using System.Security.Claims;
using KlinikWeb.Data;
using KlinikWeb.Models;
using KlinikWeb.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

public class AccountController : Controller
{
    private readonly KlinikDbContext _db;
    public AccountController(KlinikDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == vm.Username.Trim());
        if (user == null || !CekPassword(vm.Password, user.Password))
        {
            ModelState.AddModelError(string.Empty, "Username atau password salah.");
            return View(vm);
        }

        await MasukkanUser(user, vm.RememberMe);

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return LocalRedirect(vm.ReturnUrl);

        return user.Role == "Admin"
            ? RedirectToAction("Dashboard", "Home")
            : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new RegisterVM());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        var username = (vm.Username ?? string.Empty).Trim();

        if (await _db.Users.AnyAsync(u => u.Username == username))
            ModelState.AddModelError(nameof(vm.Username), "Username sudah dipakai, coba yang lain.");

        if (vm.BirthDate.HasValue && vm.BirthDate.Value > Helpers.WaktuHelper.Hari)
            ModelState.AddModelError(nameof(vm.BirthDate), "Tanggal lahir tidak boleh di masa depan.");

        if (!ModelState.IsValid) return View(vm);

        var patient = new Patient
        {
            Name = vm.Name.Trim(),
            BirthDate = vm.BirthDate,
            Gender = vm.Gender,
            Phone = vm.Phone?.Trim(),
            Address = vm.Address?.Trim()
        };

        var user = new User
        {
            Username = username,
            Password = BCrypt.Net.BCrypt.HashPassword(vm.Password, 10),
            Role = "Pasien",
            Patient = patient
        };

        // Satu SaveChanges = satu transaksi: pasien dan akun tersimpan bersamaan atau tidak sama sekali.
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await MasukkanUser(user, false);
        TempData["Success"] = "Pendaftaran berhasil. Silakan pilih jadwal dokter untuk membuat janji temu.";
        return RedirectToAction("Index", "Jadwal");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    private static bool CekPassword(string input, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(input, hash); }
        catch { return false; } // hash tidak valid / bukan BCrypt
    }

    private async Task MasukkanUser(User user, bool persistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role)
        };
        if (user.PatientId.HasValue)
            claims.Add(new Claim("PatientId", user.PatientId.Value.ToString()));
        else if (user.Patient != null)
            claims.Add(new Claim("PatientId", user.Patient.Id.ToString()));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = persistent });
    }
}
