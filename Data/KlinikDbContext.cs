using KlinikWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace KlinikWeb.Data;

public class KlinikDbContext : DbContext
{
    public KlinikDbContext(DbContextOptions<KlinikDbContext> options) : base(options) { }

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Relasi mengikuti foreign key yang sudah ada di klinik.sql
        b.Entity<Appointment>()
            .HasOne(a => a.Patient).WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Appointment>()
            .HasOne(a => a.Doctor).WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Appointment>()
            .HasOne(a => a.Schedule).WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ScheduleId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<Doctor>()
            .HasOne(d => d.Specialty).WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecialtyId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Schedule>()
            .HasOne(s => s.Doctor).WithMany(d => d.Schedules)
            .HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<User>()
            .HasOne(u => u.Patient).WithMany(p => p.Users)
            .HasForeignKey(u => u.PatientId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<User>().HasIndex(u => u.Username).IsUnique();

        b.Entity<User>().Property(u => u.CreatedAt).ValueGeneratedOnAdd();
    }
}
