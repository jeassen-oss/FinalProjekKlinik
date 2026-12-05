using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("patients")]
public class Patient
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
    [StringLength(100, ErrorMessage = "Maksimal 100 karakter.")]
    [Display(Name = "Nama lengkap")]
    public string Name { get; set; } = string.Empty;

    [Column("birthDate")]
    [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
    [Display(Name = "Tanggal lahir")]
    public DateOnly? BirthDate { get; set; }

    [Column("gender")]
    [Required(ErrorMessage = "Pilih jenis kelamin.")]
    [StringLength(20)]
    [Display(Name = "Jenis kelamin")]
    public string? Gender { get; set; }

    [Column("phone")]
    [Required(ErrorMessage = "Nomor telepon wajib diisi.")]
    [StringLength(20, ErrorMessage = "Maksimal 20 karakter.")]
    [RegularExpression(@"^[0-9+\-\s]+$", ErrorMessage = "Nomor telepon hanya boleh berisi angka.")]
    [Display(Name = "Nomor telepon")]
    public string? Phone { get; set; }

    [Column("address")]
    [Required(ErrorMessage = "Alamat wajib diisi.")]
    [Display(Name = "Alamat")]
    public string? Address { get; set; }

    [ValidateNever]
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [ValidateNever]
    public ICollection<User> Users { get; set; } = new List<User>();
}
