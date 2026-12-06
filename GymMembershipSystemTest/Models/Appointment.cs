using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMembershipSystemTest.Models
{
    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        [Display(Name = "No-Show")]
        NoShow,
        Cancelled
    }

    [Table("Appointment")]
    public class Appointment
    {
        public int Id { get; set; }

        [ForeignKey("Member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        [ForeignKey("PersonalTrainer")]
        [Display(Name = "Trainer")]
        public int PersonalTrainerId { get; set; }
        public PersonalTrainer? PersonalTrainer { get; set; }

        [ForeignKey("Location")]
        [Display(Name = "Location")]
        public int LocationId { get; set; }
        public Location? Location { get; set; }

        [Required]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}
