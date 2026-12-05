using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("appointments")]
public class Appointment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("patientId")]
    public int PatientId { get; set; }

    [Column("doctorId")]
    public int DoctorId { get; set; }

    [Column("appointmentDate")]
    public DateOnly AppointmentDate { get; set; }

    [Column("appointmentTime")]
    public TimeOnly? AppointmentTime { get; set; }

    [Column("complaint")]
    public string? Complaint { get; set; }

    [Column("status")]
    [StringLength(30)]
    public string Status { get; set; } = StatusJanji.Pending;

    [Column("scheduleId")]
    public int? ScheduleId { get; set; }

    [ValidateNever] public Patient? Patient { get; set; }
    [ValidateNever] public Doctor? Doctor { get; set; }
    [ValidateNever] public Schedule? Schedule { get; set; }
}
