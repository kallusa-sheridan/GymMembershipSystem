using System.ComponentModel.DataAnnotations;

namespace GymMembershipSystemTest.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        public string Room { get; set; } = string.Empty;
    }
}