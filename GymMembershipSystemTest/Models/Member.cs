using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembershipSystemTest.Models
{
    public enum MembershipType
    {
        Student,
        Basic,
        Standard,
        Premium
    }

    public enum MemberStatus
    {
        Active,
        Frozen,
        Cancelled
    }

    [Table("Member")]
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Membership Type")]
        public MembershipType MembershipType { get; set; }

        [Range(0, 1000, ErrorMessage = "Fee must be between 0 and 1000.")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        public decimal Fee { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Join Date")]
        public DateTime JoinDate { get; set; } = DateTime.Today;

        [Required]
        public MemberStatus Status { get; set; } = MemberStatus.Active;

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
