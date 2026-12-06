using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembershipSystemTest.Models
{
    [Table("Location")]
    public class Location
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Branch")]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Room { get; set; } = string.Empty;

        //for dropdowns, not saved in db
        [NotMapped]
        public string DisplayName => $"{BranchName} - {Room}";

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
