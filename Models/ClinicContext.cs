using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    public class ClinicContext : DbContext
    {
        public ClinicContext(DbContextOptions<ClinicContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Patient>().HasData(
                new Patient { PatientId = 1, Name = "Sami", Password = "123", Phone = "059900001", Email = "sami@gmail.com" },
                new Patient { PatientId = 2, Name = "Eyad", Password = "123", Phone = "059900002", Email = "eyad@gmail.com" },
                new Patient { PatientId = 3, Name = "Qais", Password = "123", Phone = "059900003", Email = "qais@gmail.com" },
                new Patient { PatientId = 4, Name = "Ahmad", Password = "123", Phone = "059900004", Email = "ahmad@gmail.com" },
                new Patient { PatientId = 5, Name = "Mohammad", Password = "123", Phone = "059900005", Email = "mohammad@gmail.com" },
                new Patient { PatientId = 6, Name = "Yousef", Password = "123", Phone = "059900006", Email = "yousef@gmail.com" },
                new Patient { PatientId = 7, Name = "Omar", Password = "123", Phone = "059900007", Email = "omar@gmail.com" },
                new Patient { PatientId = 8, Name = "Ali", Password = "123", Phone = "059900008", Email = "ali@gmail.com" },
                new Patient { PatientId = 9, Name = "Hassan", Password = "123", Phone = "059900009", Email = "hassan@gmail.com" },
                new Patient { PatientId = 10, Name = "Khaled", Password = "123", Phone = "059900010", Email = "khaled@gmail.com" }
                );



            modelBuilder.Entity<Appointment>().HasData(
                new Appointment { AppointmentId = 1, Title = "فحص عام", Date = DateTime.Parse("2025-09-15 08:00"), Description = "فحص طبي شامل" },
                new Appointment { AppointmentId = 2, Title = "قياس ضغط الدم", Date = DateTime.Parse("2025-09-15 08:30"), Description = "فحص ضغط الدم" },
                new Appointment { AppointmentId = 3, Title = "فحص سكر الدم", Date = DateTime.Parse("2025-09-15 09:00"), Description = "تحليل سكر سريع" },
                new Appointment { AppointmentId = 4, Title = "استشارة طبية", Date = DateTime.Parse("2025-09-15 09:30"), Description = "استشارة مع طبيب عام" },
                new Appointment { AppointmentId = 5, Title = "علاج نزلة برد", Date = DateTime.Parse("2025-09-15 10:00"), Description = "تشخيص وعلاج أعراض الزكام" },
                new Appointment { AppointmentId = 6, Title = "آلام المعدة", Date = DateTime.Parse("2025-09-15 10:30"), Description = "فحص الجهاز الهضمي" },
                new Appointment { AppointmentId = 7, Title = "فحص أطفال", Date = DateTime.Parse("2025-09-15 11:00"), Description = "متابعة صحة الأطفال" },
                new Appointment { AppointmentId = 8, Title = "تجديد وصفة طبية", Date = DateTime.Parse("2025-09-15 11:30"), Description = "تجديد أدوية مزمنة" },
                new Appointment { AppointmentId = 9, Title = "فحص تعب وإرهاق", Date = DateTime.Parse("2025-09-15 12:00"), Description = "تشخيص أسباب التعب" },
                new Appointment { AppointmentId = 10, Title = "فحص حرارة", Date = DateTime.Parse("2025-09-15 12:30"), Description = "تشخيص الحمى" }
            );
        }
    }
}
