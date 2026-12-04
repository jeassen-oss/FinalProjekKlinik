using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

[Authorize(Roles = "Admin")]
public class PasienController : Controller
{
    private readonly KlinikDbContext _db;
    public PasienController(KlinikDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Patients.Include(p => p.Users).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Name.Contains(q) || (p.Phone != null && p.Phone.Contains(q)));

        ViewBag.Q = q;
        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _db.Patients.Include(p => p.Users).FirstOrDefaultAsync(p => p.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BirthDate,Gender,Phone,Address")] Patient input)
    {
        if (id != input.Id) return BadRequest();
        var model = await _db.Patients.Include(p => p.Users).FirstOrDefaultAsync(p => p.Id == id);
        if (model == null) return NotFound();

        if (input.BirthDate.HasValue && input.BirthDate.Value > WaktuHelper.Hari)
            ModelState.AddModelError(nameof(input.BirthDate), "Tanggal lahir tidak boleh di masa depan.");

        if (!ModelState.IsValid)
        {
            input.Users = model.Users;
            return View(input);
        }

        model.Name = input.Name.Trim();
        model.BirthDate = input.BirthDate;
        model.Gender = input.Gender;
        model.Phone = input.Phone?.Trim();
        model.Address = input.Address?.Trim();
        await _db.SaveChangesAsync();

        TempData["Success"] = "Data pasien diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _db.Patients.FindAsync(id);
        if (model != null)
        {
            // Akun login pasien ikut dihapus supaya tidak ada akun "yatim".
            _db.Users.RemoveRange(_db.Users.Where(u => u.PatientId == id));
            _db.Patients.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Pasien beserta akun dan janji temunya dihapus.";
        }
        return RedirectToAction(nameof(Index));
    }
}
