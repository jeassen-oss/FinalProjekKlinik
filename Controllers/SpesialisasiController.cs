using KlinikWeb.Data;
using KlinikWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

[Authorize(Roles = "Admin")]
public class SpesialisasiController : Controller
{
    private readonly KlinikDbContext _db;
    public SpesialisasiController(KlinikDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Specialties.Include(s => s.Doctors).OrderBy(s => s.Name).ToListAsync());

    public IActionResult Create() => View("Form", new Specialty());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Specialty model)
    {
        await CekDuplikat(model);
        if (!ModelState.IsValid) return View("Form", model);

        model.Name = model.Name.Trim();
        _db.Specialties.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Spesialisasi ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _db.Specialties.FindAsync(id);
        if (model == null) return NotFound();
        return View("Form", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Specialty input)
    {
        if (id != input.Id) return BadRequest();
        var model = await _db.Specialties.FindAsync(id);
        if (model == null) return NotFound();

        await CekDuplikat(input);
        if (!ModelState.IsValid) return View("Form", input);

        model.Name = input.Name.Trim();
        model.Description = input.Description?.Trim();
        await _db.SaveChangesAsync();

        TempData["Success"] = "Spesialisasi diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _db.Specialties.Include(s => s.Doctors).FirstOrDefaultAsync(s => s.Id == id);
        if (model == null) return RedirectToAction(nameof(Index));

        if (model.Doctors.Any())
        {
            TempData["Error"] = $"Spesialisasi \"{model.Name}\" masih dipakai {model.Doctors.Count} dokter. Pindahkan dokternya dulu.";
            return RedirectToAction(nameof(Index));
        }

        _db.Specialties.Remove(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Spesialisasi dihapus.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CekDuplikat(Specialty m)
    {
        var nama = m.Name?.Trim();
        if (string.IsNullOrEmpty(nama)) return;
        if (await _db.Specialties.AnyAsync(s => s.Name == nama && s.Id != m.Id))
            ModelState.AddModelError(nameof(m.Name), "Spesialisasi ini sudah ada.");
    }
}
