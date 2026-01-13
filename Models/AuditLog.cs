using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCAMiniEHR.Models
{
    [Table("AuditLog", Schema = "Healthcare")]
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Action { get; set; }

        [Required]
        [StringLength(100)]
        public string TableName { get; set; }

        public int RecordId { get; set; }

        public DateTime Date { get; set; }

        [StringLength(1000)]
        public string Details { get; set; }
    }
}
