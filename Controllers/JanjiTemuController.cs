using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using KlinikWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

[Authorize]
public class JanjiTemuController : Controller
{
    private readonly KlinikDbContext _db;
    public JanjiTemuController(KlinikDbContext db) => _db = db;

    // Admin melihat semua janji temu, pasien hanya melihat miliknya sendiri.
    public async Task<IActionResult> Index(string? status)
    {
        var admin = User.IsInRole("Admin");

        var q = _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.Specialty)
            .AsQueryable();

        if (!admin)
        {
            var pid = User.PatientId();
            if (pid == null) return Forbid();
            q = q.Where(a => a.PatientId == pid);
        }

        var items = await q
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(status))
            items = items.Where(a => StatusJanji.Normal(a.Status) == status).ToList();

        return View(new JanjiTemuIndexVM { Items = items, Status = status, Admin = admin });
    }

    // ---------- Pasien: buat janji temu ----------

    [Authorize(Roles = "Pasien")]
    public async Task<IActionResult> Create(int? scheduleId)
    {
        if (scheduleId == null)
        {
            TempData["Error"] = "Pilih jadwal dokter terlebih dahulu.";
            return RedirectToAction("Index", "Jadwal");
        }

        var vm = await BuatVm(scheduleId.Value, null, null);
        if (vm == null) return NotFound();
        return View(vm);
    }

    [Authorize(Roles = "Pasien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JanjiTemuCreateVM vm)
    {
        var pid = User.PatientId();
        if (pid == null) return Forbid();

        var jadwal = await _db.Schedules.FindAsync(vm.ScheduleId);
        if (jadwal == null) return NotFound();

        if (vm.Tanggal == null)
        {
            ModelState.AddModelError(nameof(vm.Tanggal), "Pilih tanggal kunjungan.");
        }
        else
        {
            var tgl = vm.Tanggal.Value;
            var hariIni = WaktuHelper.Hari;
            var jamSekarang = TimeOnly.FromDateTime(WaktuHelper.Sekarang);

            if (tgl < hariIni)
                ModelState.AddModelError(nameof(vm.Tanggal), "Tanggal sudah lewat.");
            else if (!WaktuHelper.CocokHari(jadwal.Day, tgl))
                ModelState.AddModelError(nameof(vm.Tanggal), $"Dokter ini hanya praktik hari {WaktuHelper.HariIndonesia(jadwal.Day)}.");
            else if (tgl == hariIni && jadwal.EndTime.HasValue && jamSekarang >= jadwal.EndTime.Value)
                ModelState.AddModelError(nameof(vm.Tanggal), "Jam praktik hari ini sudah selesai.");
            else
            {
                var sudahAda = await _db.Appointments.AnyAsync(a =>
                    a.PatientId == pid && a.ScheduleId == jadwal.Id && a.AppointmentDate == tgl &&
                    !StatusJanji.NonAktif.Contains(a.Status));
                if (sudahAda)
                    ModelState.AddModelError(nameof(vm.Tanggal), "Anda sudah punya janji temu di jadwal dan tanggal ini.");

                var terpakai = await _db.Appointments.CountAsync(a =>
                    a.ScheduleId == jadwal.Id && a.AppointmentDate == tgl &&
                    !StatusJanji.NonAktif.Contains(a.Status));
                if (terpakai >= jadwal.Quota)
                    ModelState.AddModelError(nameof(vm.Tanggal), "Kuota pada tanggal ini sudah penuh. Pilih tanggal lain.");
            }
        }

        if (!ModelState.IsValid)
        {
            var ulang = await BuatVm(vm.ScheduleId, vm.Tanggal, vm.Keluhan);
            return View(ulang);
        }

        _db.Appointments.Add(new Appointment
        {
            PatientId = pid.Value,
            DoctorId = jadwal.DoctorId!.Value,
            ScheduleId = jadwal.Id,
            AppointmentDate = vm.Tanggal!.Value,
            AppointmentTime = jadwal.StartTime,
            Complaint = vm.Keluhan?.Trim(),
            Status = StatusJanji.Pending
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Janji temu terkirim. Tunggu konfirmasi dari admin klinik.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Pasien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Batal(int id)
    {
        var pid = User.PatientId();
        var janji = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.PatientId == pid);
        if (janji == null) return NotFound();

        if (StatusJanji.Normal(janji.Status) is StatusJanji.Pending or StatusJanji.Confirmed)
        {
            janji.Status = StatusJanji.Cancelled;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Janji temu dibatalkan.";
        }
        else
        {
            TempData["Error"] = "Janji temu ini tidak bisa dibatalkan lagi.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- Admin: konfirmasi ----------

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Konfirmasi(int id, string? kembali)
        => UbahStatus(id, StatusJanji.Pending, StatusJanji.Confirmed, "Janji temu dikonfirmasi.", kembali);

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Tolak(int id, string? kembali)
        => UbahStatus(id, StatusJanji.Pending, StatusJanji.Rejected, "Janji temu ditolak.", kembali);

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Selesai(int id, string? kembali)
        => UbahStatus(id, StatusJanji.Confirmed, StatusJanji.Completed, "Janji temu ditandai selesai.", kembali);

    private async Task<IActionResult> UbahStatus(int id, string dari, string ke, string pesan, string? kembali)
    {
        var janji = await _db.Appointments.FindAsync(id);
        if (janji == null) return NotFound();

        if (StatusJanji.Normal(janji.Status) == dari)
        {
            janji.Status = ke;
            await _db.SaveChangesAsync();
            TempData["Success"] = pesan;
        }
        else
        {
            TempData["Error"] = "Status janji temu sudah berubah, muat ulang halaman.";
        }

        return kembali == "dashboard"
            ? RedirectToAction("Dashboard", "Home")
            : RedirectToAction(nameof(Index));
    }

    // ---------- util ----------

    private async Task<JanjiTemuCreateVM?> BuatVm(int scheduleId, DateOnly? tanggal, string? keluhan)
    {
        var jadwal = await _db.Schedules
            .Include(s => s.Doctor).ThenInclude(d => d!.Specialty)
            .FirstOrDefaultAsync(s => s.Id == scheduleId);
        if (jadwal == null) return null;

        var hariIni = WaktuHelper.Hari;
        var jamSekarang = TimeOnly.FromDateTime(WaktuHelper.Sekarang);
        var vm = new JanjiTemuCreateVM
        {
            ScheduleId = scheduleId,
            Schedule = jadwal,
            Tanggal = tanggal,
            Keluhan = keluhan
        };

        // 5 tanggal terdekat yang jatuh pada hari praktik dokter, lengkap dengan sisa kuota.
        for (var i = 0; i < 35 && vm.Pilihan.Count < 5; i++)
        {
            var tgl = hariIni.AddDays(i);
            if (!WaktuHelper.CocokHari(jadwal.Day, tgl)) continue;
            if (i == 0 && jadwal.EndTime.HasValue && jamSekarang >= jadwal.EndTime.Value) continue;

            var terpakai = await _db.Appointments.CountAsync(a =>
                a.ScheduleId == jadwal.Id && a.AppointmentDate == tgl &&
                !StatusJanji.NonAktif.Contains(a.Status));

            vm.Pilihan.Add(new TanggalPilihan { Tanggal = tgl, Sisa = Math.Max(0, jadwal.Quota - terpakai) });
        }
        return vm;
    }
}
