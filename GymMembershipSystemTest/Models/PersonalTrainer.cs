using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembershipSystemTest.Models
{
    [Table("PersonalTrainer")]
    public class PersonalTrainer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Fee must be between 0 and 1000.")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Session Fee")]
        public decimal SessionFee { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
