using System.ComponentModel.DataAnnotations;

namespace Clinic.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required ]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
       
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
