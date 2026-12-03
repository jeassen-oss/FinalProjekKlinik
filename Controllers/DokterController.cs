using KlinikWeb.Data;
using KlinikWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

[Authorize(Roles = "Admin")]
public class DokterController : Controller
{
    private readonly KlinikDbContext _db;
    public DokterController(KlinikDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Doctors.Include(d => d.Specialty).Include(d => d.Schedules).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(d => d.Name.Contains(q));

        ViewBag.Q = q;
        return View(await query.OrderBy(d => d.Name).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await IsiDropdown();
        return View("Form", new Doctor());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Phone,SpecialtyId")] Doctor model)
    {
        if (!ModelState.IsValid)
        {
            await IsiDropdown();
            return View("Form", model);
        }

        model.Name = model.Name.Trim();
        _db.Doctors.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Dokter ditambahkan. Jangan lupa atur jadwal praktiknya.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _db.Doctors.FindAsync(id);
        if (model == null) return NotFound();
        await IsiDropdown();
        return View("Form", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Phone,SpecialtyId")] Doctor input)
    {
        if (id != input.Id) return BadRequest();
        var model = await _db.Doctors.FindAsync(id);
        if (model == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await IsiDropdown();
            return View("Form", input);
        }

        model.Name = input.Name.Trim();
        model.Phone = input.Phone?.Trim();
        model.SpecialtyId = input.SpecialtyId;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Data dokter diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _db.Doctors.FindAsync(id);
        if (model != null)
        {
            // Jadwal dan janji temu dokter ini ikut terhapus (ON DELETE CASCADE di database).
            _db.Doctors.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Dokter dihapus.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task IsiDropdown()
        => ViewBag.Spesialisasi = new SelectList(await _db.Specialties.OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
}
