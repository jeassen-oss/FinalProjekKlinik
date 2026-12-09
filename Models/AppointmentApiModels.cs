using System.ComponentModel.DataAnnotations;

namespace KlinikWeb.Models;

// Bentuk data yang dikirim ke klien REST API (tanpa relasi melingkar).
public record AppointmentDto(
    int Id,
    int PatientId,
    string PatientName,
    int DoctorId,
    string DoctorName,
    string? Specialty,
    int? ScheduleId,
    DateOnly Date,
    TimeOnly? Time,
    string? Complaint,
    string Status);

// Body untuk POST api/appointments
public class CreateAppointmentRequest
{
    [Required(ErrorMessage = "ScheduleId wajib diisi.")]
    public int? ScheduleId { get; set; }

    [Required(ErrorMessage = "Tanggal wajib diisi (format yyyy-MM-dd).")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Keluhan wajib diisi.")]
    [StringLength(500)]
    public string? Keluhan { get; set; }
}

// Body untuk PUT api/appointments/{id}
// Admin: isi Status. Pasien: isi Tanggal dan/atau Keluhan (hanya saat status Pending).
public class UpdateAppointmentRequest
{
    public string? Status { get; set; }
    public DateOnly? Tanggal { get; set; }

    [StringLength(500)]
    public string? Keluhan { get; set; }
}
