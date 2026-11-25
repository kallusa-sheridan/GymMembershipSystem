using System.ComponentModel.DataAnnotations;

namespace GymMembershipSystemTest.Models
{
    public class PersonalTrainer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Fee must be between 0 and 1000.")]
        public decimal SessionFee { get; set; }
    }
}