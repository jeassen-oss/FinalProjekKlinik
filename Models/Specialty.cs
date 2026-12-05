using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("specialties")]
public class Specialty
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [Required(ErrorMessage = "Nama spesialisasi wajib diisi.")]
    [StringLength(100, ErrorMessage = "Maksimal 100 karakter.")]
    [Display(Name = "Nama spesialisasi")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    [Display(Name = "Deskripsi")]
    public string? Description { get; set; }

    [ValidateNever]
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
