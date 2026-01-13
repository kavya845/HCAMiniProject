using Microsoft.EntityFrameworkCore;
using HCAMiniEHR.Models;

namespace HCAMiniEHR.Data
{
    public class HCAMiniEHRContext : DbContext
    {
        public HCAMiniEHRContext(DbContextOptions<HCAMiniEHRContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<LabOrder> LabOrders { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // New DbSet for doctors
        public DbSet<Doctor> Doctors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Healthcare");

            // Additional configuration if needed
            modelBuilder.Entity<Patient>().ToTable("Patient", "Healthcare");
            modelBuilder.Entity<Appointment>().ToTable("Appointment", "Healthcare", tb => tb.HasTrigger("trg_AuditAppointment"));
            modelBuilder.Entity<LabOrder>().ToTable("LabOrder", "Healthcare");
            modelBuilder.Entity<AuditLog>().ToTable("AuditLog", "Healthcare");

            // Map Doctor
            modelBuilder.Entity<Doctor>().ToTable("Doctor", "Healthcare");

            // Correct relationship: Appointment.DoctorId -> Doctor.Id
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)    // <-- fixed here
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}