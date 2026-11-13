using Microsoft.EntityFrameworkCore;
using MedicalApi.Models;

namespace MedicalApi.Data;

public class ClinicDbContext : DbContext
{
    public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Spravka> Spravkas { get; set; }
    public DbSet<SpravkaType> SpravkaTypes { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Таблица пациентов
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("patients");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Name).HasColumnName("name");
            entity.Property(p => p.Gender).HasColumnName("gender");
            entity.Property(p => p.BirthDate).HasColumnName("birth_date");
            entity.Property(p => p.Phone).HasColumnName("phone");
            entity.Property(p => p.Address).HasColumnName("address");
            entity.Property(p => p.PolicyNumber).HasColumnName("policy_number");
            entity.Property(p => p.HasAllergy).HasColumnName("has_allergy");
        });

        // Таблица видов справок
        modelBuilder.Entity<SpravkaType>(entity =>
        {
            entity.ToTable("spravka_types");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Id).HasColumnName("id");
            entity.Property(s => s.Name).HasColumnName("name");
            entity.Property(s => s.Price).HasColumnName("price");
            entity.Property(s => s.ValidDays).HasColumnName("valid_days");
            entity.Property(s => s.NeedsDoctorExam).HasColumnName("needs_doctor_exam");
            entity.Property(s => s.ForChildren).HasColumnName("for_children");
        });

        // Таблица выданных справок
        modelBuilder.Entity<Spravka>(entity =>
        {
            entity.ToTable("spravkas");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Id).HasColumnName("id");
            entity.Property(s => s.PatientId).HasColumnName("patient_id");
            entity.Property(s => s.SpravkaTypeId).HasColumnName("spravka_type_id");
            entity.Property(s => s.Name).HasColumnName("name");
            entity.Property(s => s.Price).HasColumnName("price");
            entity.Property(s => s.IssuedAt).HasColumnName("issued_at");

            entity.HasOne(s => s.Patient)
                .WithMany(p => p.Spravkas)
                .HasForeignKey(s => s.PatientId);

            entity.HasOne(s => s.SpravkaType)
                .WithMany(t => t.Spravkas)
                .HasForeignKey(s => s.SpravkaTypeId);
        });

        // Таблица врачей
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("doctors");
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Id).HasColumnName("id");
            entity.Property(d => d.Name).HasColumnName("name");
            entity.Property(d => d.Specialization).HasColumnName("specialization");
            entity.Property(d => d.Phone).HasColumnName("phone");
        });

        // Таблица приемов
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("appointments");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Id).HasColumnName("id");
            entity.Property(a => a.PatientId).HasColumnName("patient_id");
            entity.Property(a => a.DoctorId).HasColumnName("doctor_id");
            entity.Property(a => a.AppointmentDate).HasColumnName("appointment_date");
            entity.Property(a => a.Reason).HasColumnName("reason");
            entity.Property(a => a.Status).HasColumnName("status");

            entity.HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId);

            entity.HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId);
        });
    }
}
