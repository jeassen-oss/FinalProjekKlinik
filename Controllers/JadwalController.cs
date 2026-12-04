using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using KlinikWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

public class JadwalController : Controller
{
    private readonly KlinikDbContext _db;
    public JadwalController(KlinikDbContext db) => _db = db;

    // Terbuka untuk siapa saja: calon pasien boleh melihat jadwal sebelum mendaftar.
    public async Task<IActionResult> Index(int? spesialisasiId, string? hari)
    {
        var data = await _db.Schedules
            .Include(s => s.Doctor).ThenInclude(d => d!.Specialty)
            .ToListAsync();

        if (spesialisasiId.HasValue)
            data = data.Where(s => s.Doctor?.SpecialtyId == spesialisasiId).ToList();

        if (!string.IsNullOrWhiteSpace(hari))
            data = data.Where(s => WaktuHelper.HariIndonesia(s.Day) == hari).ToList();

        var vm = new JadwalIndexVM
        {
            Items = data.OrderBy(s => WaktuHelper.UrutHari(s.Day)).ThenBy(s => s.StartTime).ToList(),
            Spesialisasi = await _db.Specialties.OrderBy(s => s.Name).ToListAsync(),
            SpesialisasiId = spesialisasiId,
            Hari = hari
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await IsiDropdown();
        return View("Form", new Schedule());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DoctorId,Day,StartTime,EndTime,Quota")] Schedule model)
    {
        Validasi(model);
        if (!ModelState.IsValid)
        {
            await IsiDropdown();
            return View("Form", model);
        }

        _db.Schedules.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Jadwal praktik ditambahkan.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _db.Schedules.FindAsync(id);
        if (model == null) return NotFound();
        await IsiDropdown();
        return View("Form", model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,DoctorId,Day,StartTime,EndTime,Quota")] Schedule input)
    {
        if (id != input.Id) return BadRequest();
        var model = await _db.Schedules.FindAsync(id);
        if (model == null) return NotFound();

        Validasi(input);
        if (!ModelState.IsValid)
        {
            await IsiDropdown();
            return View("Form", input);
        }

        model.DoctorId = input.DoctorId;
        model.Day = input.Day;
        model.StartTime = input.StartTime;
        model.EndTime = input.EndTime;
        model.Quota = input.Quota;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Jadwal praktik diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _db.Schedules.FindAsync(id);
        if (model != null)
        {
            _db.Schedules.Remove(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Jadwal praktik dihapus.";
        }
        return RedirectToAction(nameof(Index));
    }

    private void Validasi(Schedule m)
    {
        if (m.StartTime.HasValue && m.EndTime.HasValue && m.EndTime <= m.StartTime)
            ModelState.AddModelError(nameof(m.EndTime), "Jam selesai harus setelah jam mulai.");
    }

    private async Task IsiDropdown()
    {
        ViewBag.Dokter = new SelectList(await _db.Doctors.OrderBy(d => d.Name).ToListAsync(), "Id", "Name");
        ViewBag.Hari = new SelectList(WaktuHelper.UrutanHari);
    }
}
