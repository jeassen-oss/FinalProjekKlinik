using System.ComponentModel.DataAnnotations;
using KlinikWeb.Models;

namespace KlinikWeb.ViewModels;

public class LoginVM
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ingat saya di perangkat ini")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterVM
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    [StringLength(50, MinimumLength = 4, ErrorMessage = "Username 4 sampai 50 karakter.")]
    [RegularExpression(@"^[a-zA-Z0-9_.]+$", ErrorMessage = "Username hanya boleh huruf, angka, titik, dan garis bawah.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ulangi password Anda.")]
    [Compare(nameof(Password), ErrorMessage = "Password tidak sama.")]
    [DataType(DataType.Password)]
    [Display(Name = "Ulangi password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama lengkap wajib diisi.")]
    [StringLength(100, ErrorMessage = "Maksimal 100 karakter.")]
    [Display(Name = "Nama lengkap")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
    [Display(Name = "Tanggal lahir")]
    public DateOnly? BirthDate { get; set; }

    [Required(ErrorMessage = "Pilih jenis kelamin.")]
    [Display(Name = "Jenis kelamin")]
    public string? Gender { get; set; }

    [Required(ErrorMessage = "Nomor telepon wajib diisi.")]
    [StringLength(20, ErrorMessage = "Maksimal 20 karakter.")]
    [RegularExpression(@"^[0-9+\-\s]+$", ErrorMessage = "Nomor telepon hanya boleh berisi angka.")]
    [Display(Name = "Nomor telepon")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Alamat wajib diisi.")]
    [Display(Name = "Alamat")]
    public string? Address { get; set; }
}

public class TanggalPilihan
{
    public DateOnly Tanggal { get; set; }
    public int Sisa { get; set; }
}

public class JanjiTemuCreateVM
{
    public int ScheduleId { get; set; }

    [Display(Name = "Tanggal kunjungan")]
    public DateOnly? Tanggal { get; set; }

    [Required(ErrorMessage = "Tulis keluhan Anda singkat saja.")]
    [StringLength(500, ErrorMessage = "Maksimal 500 karakter.")]
    [Display(Name = "Keluhan")]
    public string? Keluhan { get; set; }

    public Schedule? Schedule { get; set; }
    public List<TanggalPilihan> Pilihan { get; set; } = new();
}

public class TodayRow
{
    public Schedule Jadwal { get; set; } = null!;
    public int Sisa { get; set; }
    public bool Berakhir { get; set; }
}

public class HomeVM
{
    public DateOnly Hari { get; set; }
    public List<TodayRow> Baris { get; set; } = new();
    public int JumlahDokter { get; set; }
    public int JumlahSpesialis { get; set; }
}

public class DashboardVM
{
    public int Pasien { get; set; }
    public int Dokter { get; set; }
    public int Spesialisasi { get; set; }
    public int Menunggu { get; set; }
    public List<Appointment> PerluKonfirmasi { get; set; } = new();
    public List<Appointment> HariIni { get; set; } = new();
}

public class JadwalIndexVM
{
    public List<Schedule> Items { get; set; } = new();
    public List<Specialty> Spesialisasi { get; set; } = new();
    public int? SpesialisasiId { get; set; }
    public string? Hari { get; set; }
}

public class JanjiTemuIndexVM
{
    public List<Appointment> Items { get; set; } = new();
    public string? Status { get; set; }
    public bool Admin { get; set; }
}
