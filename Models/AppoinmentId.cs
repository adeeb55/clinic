using System;
using System.ComponentModel.DataAnnotations;

namespace Clinic.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        
        public string Title { get; set; } 

        public DateTime Date { get; set; }

        public string Description { get; set; }
    }
}
