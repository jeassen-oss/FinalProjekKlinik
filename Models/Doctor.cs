using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("doctors")]
public class Doctor
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [Required(ErrorMessage = "Nama dokter wajib diisi.")]
    [StringLength(100, ErrorMessage = "Maksimal 100 karakter.")]
    [Display(Name = "Nama dokter")]
    public string Name { get; set; } = string.Empty;

    [Column("phone")]
    [StringLength(20, ErrorMessage = "Maksimal 20 karakter.")]
    [RegularExpression(@"^[0-9+\-\s]*$", ErrorMessage = "Nomor telepon hanya boleh berisi angka.")]
    [Display(Name = "Nomor telepon")]
    public string? Phone { get; set; }

    [Column("specialtyId")]
    [Required(ErrorMessage = "Pilih spesialisasi.")]
    [Display(Name = "Spesialisasi")]
    public int? SpecialtyId { get; set; }

    [ValidateNever]
    public Specialty? Specialty { get; set; }

    [ValidateNever]
    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    [ValidateNever]
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
