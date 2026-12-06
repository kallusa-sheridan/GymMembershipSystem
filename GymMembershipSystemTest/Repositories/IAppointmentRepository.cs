using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Repositories
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAppointmentsAsync(AppointmentStatus? status);
        Task<Appointment?> GetAppointmentByIdAsync(int id);
        Task<Appointment?> GetAppointmentDetailsAsync(int id);
        Task<Appointment> AddAppointmentAsync(Appointment appointment);
        Task UpdateAppointmentAsync(Appointment appointment);
        Task<bool> DeleteAppointmentAsync(int id);
        Task<bool> ExistsAsync(int id);

        Task<IEnumerable<Appointment>> GetActiveAppointmentsBetweenAsync(DateTime from, DateTime to);

        Task<int> CancelScheduledAppointmentsForMemberAsync(int memberId, DateTime from);
    }
}
