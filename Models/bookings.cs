namespace Clinic.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
    }
}
