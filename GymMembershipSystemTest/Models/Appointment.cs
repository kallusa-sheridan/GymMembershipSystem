using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembershipSystemTest.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [ForeignKey("Member")]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        [ForeignKey("PersonalTrainer")]
        public int PersonalTrainerId { get; set; }
        public PersonalTrainer? PersonalTrainer { get; set; }

        [ForeignKey("Location")]
        public int LocationId { get; set; }
        public Location? Location { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string Status { get; set; } = "Scheduled";
    }
}
