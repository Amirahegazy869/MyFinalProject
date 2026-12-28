using Microsoft.EntityFrameworkCore;
using MyFinalProject.Models;

namespace MyFinalProject.Context

{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options) { }

        public DbSet<Specialty> Specialties => Set<Specialty>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<TimeSolt> TimeSlots => Set<TimeSolt>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<User> Users => Set<User>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AppointmentBooking; Trusted_Connection=True;  TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Specialty>(e =>
            {
                e.Property(s => s.Name).IsRequired().HasMaxLength(100);
                e.HasIndex(s => s.Name).IsUnique();

                e.HasData(
               new Specialty { Id = 1, Name = "Cardiology" },
               new Specialty { Id = 2, Name = "Dermatology" },
               new Specialty { Id = 3, Name = "Pediatrics" },
               new Specialty { Id = 4, Name = "Orthopedics" },
               new Specialty { Id = 5, Name = "Dentistry" });
            });

            modelBuilder.Entity<Doctor>(e =>
            {
                e.Property(d => d.FullName).IsRequired().HasMaxLength(150);
                e.Property(d => d.ClinicName).IsRequired().HasMaxLength(150);
                e.Property(d => d.ConsultationFee).HasPrecision(10, 2);

                e.HasOne(d => d.Specialty)
                 .WithMany(s => s.Doctors)
                 .HasForeignKey(d => d.SpecialtyId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- TimeSlot ----  (Doctor 1 --- * TimeSlot)
            modelBuilder.Entity<TimeSolt>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_TimeSlot_EndAfterStart", "[EndTime] > [StartTime]")); //error 

                e.HasIndex(t => new { t.DoctorId, t.StartTime }).IsUnique();

                e.HasOne(t => t.Doctor)
                 .WithMany(d => d.TimeSlots)
                 .HasForeignKey(t => t.DoctorId)
                 .OnDelete(DeleteBehavior.Cascade);

            });

            // ---- Patient ----
            modelBuilder.Entity<Patient>(e =>
            {
                e.Property(p => p.FullName).IsRequired().HasMaxLength(150);
                e.Property(p => p.Phone).IsRequired().HasMaxLength(20);
                e.Property(p => p.Email).HasMaxLength(150);
                e.HasIndex(p => p.Phone).IsUnique();
            });

            // ---- Appointment ----
            modelBuilder.Entity<Appointment>(e =>
            {
                e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

                e.HasOne(a => a.Patient)
                 .WithMany(p => p.Appointments)
                 .HasForeignKey(a => a.PatientId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Doctor)
                 .WithMany(d => d.Appointments)
                 .HasForeignKey(a => a.DoctorId)
                 .OnDelete(DeleteBehavior.Restrict);

                // TimeSlot 1 --- 0..1 Appointment
                // The UNIQUE index on TimeSlotId guarantees one slot can never be booked twice,
                // even if two requests hit the API at the same moment.
                e.HasOne(a => a.TimeSlot)
                 .WithOne(t => t.Appointment)
                 .HasForeignKey<Appointment>(a => a.TimeSlotId)
                 .OnDelete(DeleteBehavior.Restrict);


                e.HasIndex(a => a.TimeSlotId)
                 .IsUnique()
                 .HasFilter("[Status] <> 'Cancelled'");
            });
            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.Email).IsRequired().HasMaxLength(150);
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.PasswordHash).IsRequired();
                e.Property(u => u.Role).IsRequired().HasMaxLength(20);

                e.HasOne(u => u.Patient)
                 .WithOne()
                 .HasForeignKey<User>(u => u.PatientId)
                 .OnDelete(DeleteBehavior.Restrict);
            });



        }


     }
}

