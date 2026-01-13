using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCAMiniEHR.Models
{
    [Table("Doctor", Schema = "Healthcare")]
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = default!;

        [StringLength(100)]
        public string? Specialty { get; set; }

        [StringLength(200)]
        public string? ContactInfo { get; set; }

        // Not mapped column — convenience on the CLR side
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}