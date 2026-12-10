using KlinikWeb.Data;
using KlinikWeb.Helpers;
using KlinikWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Controllers.Api;

/// <summary>
/// REST API janji temu. Memakai cookie login yang sama dengan aplikasi MVC.
/// Admin melihat dan mengelola semua janji, pasien hanya janji miliknya sendiri.
/// </summary>
[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsApiController : ControllerBase
{
    private readonly KlinikDbContext _db;
    public AppointmentsApiController(KlinikDbContext db) => _db = db;

    // GET api/appointments?status=Pending
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll([FromQuery] string? status)
    {
        var q = Dasar();
        if (!User.IsInRole("Admin"))
        {
            var pid = User.PatientId();
            if (pid == null) return Forbid();
            q = q.Where(a => a.PatientId == pid);
        }

        var data = await q
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.AppointmentTime)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(status))
            data = data.Where(a => StatusJanji.Normal(a.Status) == StatusJanji.Normal(status)).ToList();

        return Ok(data.Select(Ke));
    }

    // GET api/appointments/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetById(int id)
    {
        var janji = await Dasar().FirstOrDefaultAsync(a => a.Id == id);
        if (janji == null || !BolehAkses(janji)) return NotFound(new { pesan = "Janji temu tidak ditemukan." });
        return Ok(Ke(janji));
    }

    // POST api/appointments  (khusus pasien)
    [HttpPost]
    [Authorize(Roles = "Pasien")]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentRequest req)
    {
        var pid = User.PatientId();
        if (pid == null) return Forbid();

        var jadwal = await _db.Schedules.FindAsync(req.ScheduleId);
        if (jadwal == null) return NotFound(new { pesan = "Jadwal tidak ditemukan." });

        var salah = await CekTanggal(jadwal, req.Tanggal!.Value, pid.Value, 0);
        if (salah != null) return BadRequest(new { pesan = salah });

        var janji = new Appointment
        {
            PatientId = pid.Value,
            DoctorId = jadwal.DoctorId!.Value,
            ScheduleId = jadwal.Id,
            AppointmentDate = req.Tanggal.Value,
            AppointmentTime = jadwal.StartTime,
            Complaint = req.Keluhan?.Trim(),
            Status = StatusJanji.Pending
        };
        _db.Appointments.Add(janji);
        await _db.SaveChangesAsync();

        var hasil = await Dasar().FirstAsync(a => a.Id == janji.Id);
        return CreatedAtAction(nameof(GetById), new { id = janji.Id }, Ke(hasil));
    }

    // PUT api/appointments/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> Update(int id, UpdateAppointmentRequest req)
    {
        var janji = await Dasar().FirstOrDefaultAsync(a => a.Id == id);
        if (janji == null || !BolehAkses(janji)) return NotFound(new { pesan = "Janji temu tidak ditemukan." });

        var saatIni = StatusJanji.Normal(janji.Status);

        if (User.IsInRole("Admin"))
        {
            // Admin mengubah status: Pending -> Confirmed/Rejected, Confirmed -> Completed.
            if (string.IsNullOrWhiteSpace(req.Status) ||
                !StatusJanji.Semua.Contains(req.Status.Trim(), StringComparer.OrdinalIgnoreCase))
                return BadRequest(new { pesan = "Status harus salah satu dari: " + string.Join(", ", StatusJanji.Semua) });

            var ke = StatusJanji.Normal(req.Status);
            var boleh = (saatIni, ke) is
                (StatusJanji.Pending, StatusJanji.Confirmed) or
                (StatusJanji.Pending, StatusJanji.Rejected) or
                (StatusJanji.Confirmed, StatusJanji.Completed);
            if (!boleh)
                return Conflict(new { pesan = $"Status {saatIni} tidak bisa diubah menjadi {ke}." });

            janji.Status = ke;
        }
        else
        {
            // Pasien hanya boleh mengubah tanggal dan keluhan selama janji masih Pending.
            if (saatIni != StatusJanji.Pending)
                return Conflict(new { pesan = "Hanya janji berstatus Pending yang bisa diubah." });

            if (req.Tanggal != null && req.Tanggal != janji.AppointmentDate)
            {
                if (janji.Schedule == null)
                    return Conflict(new { pesan = "Jadwal janji ini sudah tidak tersedia." });

                var salah = await CekTanggal(janji.Schedule, req.Tanggal.Value, janji.PatientId, janji.Id);
                if (salah != null) return BadRequest(new { pesan = salah });
                janji.AppointmentDate = req.Tanggal.Value;
            }
            if (req.Keluhan != null) janji.Complaint = req.Keluhan.Trim();
        }

        await _db.SaveChangesAsync();
        return Ok(Ke(janji));
    }

    // DELETE api/appointments/5
    // Admin menghapus data janji, pasien membatalkan janji miliknya sendiri.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var janji = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (janji == null || !BolehAkses(janji)) return NotFound(new { pesan = "Janji temu tidak ditemukan." });

        if (User.IsInRole("Admin"))
        {
            _db.Appointments.Remove(janji);
        }
        else
        {
            var s = StatusJanji.Normal(janji.Status);
            if (s is not (StatusJanji.Pending or StatusJanji.Confirmed))
                return Conflict(new { pesan = "Janji temu ini tidak bisa dibatalkan lagi." });
            janji.Status = StatusJanji.Cancelled;
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- util ----------

    private IQueryable<Appointment> Dasar() => _db.Appointments
        .Include(a => a.Patient)
        .Include(a => a.Schedule)
        .Include(a => a.Doctor).ThenInclude(d => d!.Specialty);

    private bool BolehAkses(Appointment a)
        => User.IsInRole("Admin") || a.PatientId == User.PatientId();

    // Aturan yang sama dengan form MVC: tanggal, hari praktik, jam, duplikat, dan kuota.
    private async Task<string?> CekTanggal(Schedule jadwal, DateOnly tgl, int patientId, int kecualiId)
    {
        var hariIni = WaktuHelper.Hari;
        var jam = TimeOnly.FromDateTime(WaktuHelper.Sekarang);

        if (tgl < hariIni) return "Tanggal sudah lewat.";
        if (!WaktuHelper.CocokHari(jadwal.Day, tgl))
            return $"Dokter ini hanya praktik hari {WaktuHelper.HariIndonesia(jadwal.Day)}.";
        if (tgl == hariIni && jadwal.EndTime.HasValue && jam >= jadwal.EndTime.Value)
            return "Jam praktik hari ini sudah selesai.";

        var aktif = _db.Appointments.Where(a =>
            a.ScheduleId == jadwal.Id && a.AppointmentDate == tgl &&
            a.Id != kecualiId && !StatusJanji.NonAktif.Contains(a.Status));

        if (await aktif.AnyAsync(a => a.PatientId == patientId))
            return "Anda sudah punya janji temu di jadwal dan tanggal ini.";
        if (await aktif.CountAsync() >= jadwal.Quota)
            return "Kuota pada tanggal ini sudah penuh.";

        return null;
    }

    private static AppointmentDto Ke(Appointment a) => new(
        a.Id, a.PatientId, a.Patient?.Name ?? "-",
        a.DoctorId, a.Doctor?.Name ?? "-", a.Doctor?.Specialty?.Name,
        a.ScheduleId, a.AppointmentDate, a.AppointmentTime,
        a.Complaint, StatusJanji.Normal(a.Status));
}
