using System.ComponentModel.DataAnnotations;

namespace GymMembershipSystemTest.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string MembershipType { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Fee must be between 0 and 1000.")]
        public decimal Fee { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}