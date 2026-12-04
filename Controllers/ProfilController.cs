using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

[Authorize(Roles = "Pasien")]
public class ProfilController : Controller
{
    private readonly KlinikDbContext _db;
    public ProfilController(KlinikDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pid = User.PatientId();
        var pasien = await _db.Patients.FindAsync(pid);
        if (pasien == null) return NotFound();
        return View(pasien);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("Name,BirthDate,Gender,Phone,Address")] Patient input)
    {
        var pid = User.PatientId();
        var pasien = await _db.Patients.FindAsync(pid);
        if (pasien == null) return NotFound();

        if (input.BirthDate.HasValue && input.BirthDate.Value > WaktuHelper.Hari)
            ModelState.AddModelError(nameof(input.BirthDate), "Tanggal lahir tidak boleh di masa depan.");

        if (!ModelState.IsValid)
        {
            input.Id = pasien.Id;
            return View(input);
        }

        pasien.Name = input.Name.Trim();
        pasien.BirthDate = input.BirthDate;
        pasien.Gender = input.Gender;
        pasien.Phone = input.Phone?.Trim();
        pasien.Address = input.Address?.Trim();
        await _db.SaveChangesAsync();

        TempData["Success"] = "Data diri berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }
}
