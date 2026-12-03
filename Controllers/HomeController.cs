using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using KlinikWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers;

public class HomeController : Controller
{
    private readonly KlinikDbContext _db;
    public HomeController(KlinikDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var hariIni = WaktuHelper.Hari;
        var jamSekarang = TimeOnly.FromDateTime(WaktuHelper.Sekarang);

        var semua = await _db.Schedules
            .Include(s => s.Doctor).ThenInclude(d => d!.Specialty)
            .ToListAsync();

        var vm = new HomeVM
        {
            Hari = hariIni,
            JumlahDokter = await _db.Doctors.CountAsync(),
            JumlahSpesialis = await _db.Specialties.CountAsync()
        };

        foreach (var s in semua.Where(s => WaktuHelper.CocokHari(s.Day, hariIni)).OrderBy(s => s.StartTime))
        {
            var terpakai = await _db.Appointments.CountAsync(a =>
                a.ScheduleId == s.Id && a.AppointmentDate == hariIni && !StatusJanji.NonAktif.Contains(a.Status));

            vm.Baris.Add(new TodayRow
            {
                Jadwal = s,
                Sisa = Math.Max(0, s.Quota - terpakai),
                Berakhir = s.EndTime.HasValue && jamSekarang >= s.EndTime.Value
            });
        }

        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Dashboard()
    {
        var hariIni = WaktuHelper.Hari;

        IQueryable<Appointment> Dasar() => _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.Specialty);

        var menunggu = (await Dasar().ToListAsync())
            .Where(a => StatusJanji.Normal(a.Status) == StatusJanji.Pending)
            .OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime)
            .ToList();

        var vm = new DashboardVM
        {
            Pasien = await _db.Patients.CountAsync(),
            Dokter = await _db.Doctors.CountAsync(),
            Spesialisasi = await _db.Specialties.CountAsync(),
            Menunggu = menunggu.Count,
            PerluKonfirmasi = menunggu.Take(8).ToList(),
            HariIni = await Dasar()
                .Where(a => a.AppointmentDate == hariIni)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync()
        };

        return View(vm);
    }

    public IActionResult Error() => View();
}
