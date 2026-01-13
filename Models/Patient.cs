using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCAMiniEHR.Models
{
    [Table("Patient", Schema = "Healthcare")]
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Patient name should only contain letters.")]
        public string Name { get; set; }

        public DateTime DOB { get; set; }

        [Required]
        [StringLength(20)]
        public string Gender { get; set; }

        [StringLength(10)]
        [RegularExpression(@"^[0-9\s]+$", ErrorMessage = "Enter a valid 10-digit phone number.")]
        public string ContactInfo { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
