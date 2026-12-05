using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("schedules")]
public class Schedule
{
    [Column("id")]
    public int Id { get; set; }

    [Column("doctorId")]
    [Required(ErrorMessage = "Pilih dokter.")]
    [Display(Name = "Dokter")]
    public int? DoctorId { get; set; }

    [Column("day")]
    [Required(ErrorMessage = "Pilih hari praktik.")]
    [StringLength(20)]
    [Display(Name = "Hari")]
    public string? Day { get; set; }

    [Column("startTime")]
    [Required(ErrorMessage = "Jam mulai wajib diisi.")]
    [Display(Name = "Jam mulai")]
    public TimeOnly? StartTime { get; set; }

    [Column("endTime")]
    [Required(ErrorMessage = "Jam selesai wajib diisi.")]
    [Display(Name = "Jam selesai")]
    public TimeOnly? EndTime { get; set; }

    [Column("quota")]
    [Range(1, 500, ErrorMessage = "Kuota harus antara 1 dan 500.")]
    [Display(Name = "Kuota pasien per hari")]
    public int Quota { get; set; } = 10;

    [ValidateNever]
    public Doctor? Doctor { get; set; }

    [ValidateNever]
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
