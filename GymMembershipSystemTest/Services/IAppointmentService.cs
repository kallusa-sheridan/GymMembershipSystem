using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Services
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetAllAppointmentsAsync(AppointmentStatus? status);
        Task<Appointment?> GetAppointmentByIdAsync(int id);
        Task<Appointment> BookAppointmentAsync(Appointment appointment);
        Task<Appointment?> RescheduleAppointmentAsync(int id, Appointment appointment);
        Task<bool> DeleteAppointmentAsync(int id);

        //changing the status of a scheduled appointment
        Task CompleteAppointmentAsync(int id);
        Task MarkNoShowAsync(int id);
        Task CancelAppointmentAsync(int id);
    }
}
