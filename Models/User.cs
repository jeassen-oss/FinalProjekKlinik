using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KlinikWeb.Models;

[Table("users")]
public class User
{
    [Column("id")]
    public int Id { get; set; }

    [Column("username")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    /// <summary>Hash BCrypt ($2y$/$2a$), sama dengan yang dipakai aplikasi Windows Form.</summary>
    [Column("password")]
    [StringLength(255)]
    public string Password { get; set; } = string.Empty;

    [Column("role")]
    [StringLength(20)]
    public string Role { get; set; } = "Staff";

    [Column("token")]
    [StringLength(64)]
    public string? Token { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("patientId")]
    public int? PatientId { get; set; }

    [ValidateNever]
    public Patient? Patient { get; set; }
}
