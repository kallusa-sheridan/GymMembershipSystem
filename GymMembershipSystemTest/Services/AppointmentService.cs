using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;

namespace GymMembershipSystemTest.Services
{
    public class AppointmentService : IAppointmentService
    {
        //sessions are 1 hour
        public static readonly TimeSpan SessionLength = TimeSpan.FromHours(1);

        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IPersonalTrainerRepository _trainerRepo;
        private readonly ILocationRepository _locationRepo;

        public AppointmentService(
            IAppointmentRepository appointmentRepo,
            IMemberRepository memberRepo,
            IPersonalTrainerRepository trainerRepo,
            ILocationRepository locationRepo)
        {
            _appointmentRepo = appointmentRepo;
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _locationRepo = locationRepo;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync(AppointmentStatus? status)
        {
            return await _appointmentRepo.GetAllAppointmentsAsync(status);
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _appointmentRepo.GetAppointmentDetailsAsync(id);
        }

        public async Task<Appointment> BookAppointmentAsync(Appointment appointment)
        {
            await ValidateBookingAsync(appointment);

            appointment.Status = AppointmentStatus.Scheduled;
            return await _appointmentRepo.AddAppointmentAsync(appointment);
        }

        public async Task<Appointment?> RescheduleAppointmentAsync(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                throw new ArgumentException("Appointment ID mismatch.");
            }

            var existingAppointment = await _appointmentRepo.GetAppointmentByIdAsync(id);
            if (existingAppointment == null)
            {
                return null;
            }
            EnsureIsScheduled(existingAppointment);

            await ValidateBookingAsync(appointment);

            existingAppointment.MemberId = appointment.MemberId;
            existingAppointment.PersonalTrainerId = appointment.PersonalTrainerId;
            existingAppointment.LocationId = appointment.LocationId;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;

            await _appointmentRepo.UpdateAppointmentAsync(existingAppointment);
            return existingAppointment;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var appointment = await _appointmentRepo.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return false;
            }

            //only scheduled ones can be deleted, the rest are needed for the reports
            if (appointment.Status != AppointmentStatus.Scheduled)
            {
                throw new ArgumentException($"This appointment is {appointment.Status} and is kept for revenue reporting. Only scheduled appointments can be deleted.");
            }
            return await _appointmentRepo.DeleteAppointmentAsync(id);
        }

        public async Task CompleteAppointmentAsync(int id)
        {
            var appointment = await GetExistingAppointmentAsync(id);
            EnsureIsScheduled(appointment);
            EnsureHasStarted(appointment, "completed");

            appointment.Status = AppointmentStatus.Completed;
            await _appointmentRepo.UpdateAppointmentAsync(appointment);
        }

        public async Task MarkNoShowAsync(int id)
        {
            var appointment = await GetExistingAppointmentAsync(id);
            EnsureIsScheduled(appointment);
            EnsureHasStarted(appointment, "a no-show");

            appointment.Status = AppointmentStatus.NoShow;
            await _appointmentRepo.UpdateAppointmentAsync(appointment);
        }

        public async Task CancelAppointmentAsync(int id)
        {
            var appointment = await GetExistingAppointmentAsync(id);
            EnsureIsScheduled(appointment);

            appointment.Status = AppointmentStatus.Cancelled;
            await _appointmentRepo.UpdateAppointmentAsync(appointment);
        }

        //checks used for both booking and rescheduling
        private async Task ValidateBookingAsync(Appointment appointment)
        {
            //Business Rule 1: member has to be active
            var member = await _memberRepo.GetMemberByIdAsync(appointment.MemberId);
            if (member == null)
            {
                throw new ArgumentException("The selected member does not exist.");
            }
            if (member.Status != MemberStatus.Active)
            {
                throw new ArgumentException($"{member.Name}'s membership is {member.Status}. Only active members can book appointments.");
            }

            if (!await _trainerRepo.ExistsAsync(appointment.PersonalTrainerId))
            {
                throw new ArgumentException("The selected trainer does not exist.");
            }
            if (!await _locationRepo.ExistsAsync(appointment.LocationId))
            {
                throw new ArgumentException("The selected location does not exist.");
            }

            //can't book in the past
            if (appointment.AppointmentDate <= DateTime.Now)
            {
                throw new ArgumentException("Appointments must be booked for a future date and time.");
            }

            //Business Rule 2: no double booking (trainer, room or member)
            var overlapping = (await _appointmentRepo.GetActiveAppointmentsBetweenAsync(
                    appointment.AppointmentDate - SessionLength,
                    appointment.AppointmentDate + SessionLength))
                .Where(a => a.Id != appointment.Id)
                .ToList();

            if (overlapping.Any(a => a.PersonalTrainerId == appointment.PersonalTrainerId))
            {
                throw new ArgumentException("The trainer already has a session that overlaps with this time.");
            }
            if (overlapping.Any(a => a.LocationId == appointment.LocationId))
            {
                throw new ArgumentException("This room is already booked at that time.");
            }
            if (overlapping.Any(a => a.MemberId == appointment.MemberId))
            {
                throw new ArgumentException("This member already has an appointment that overlaps with this time.");
            }
        }

        private async Task<Appointment> GetExistingAppointmentAsync(int id)
        {
            var appointment = await _appointmentRepo.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                throw new ArgumentException("Appointment not found.");
            }
            return appointment;
        }

        private static void EnsureIsScheduled(Appointment appointment)
        {
            if (appointment.Status != AppointmentStatus.Scheduled)
            {
                throw new ArgumentException($"This appointment is already {appointment.Status}. Only scheduled appointments can be changed.");
            }
        }

        private static void EnsureHasStarted(Appointment appointment, string outcome)
        {
            if (appointment.AppointmentDate > DateTime.Now)
            {
                throw new ArgumentException($"An appointment cannot be marked as {outcome} before it has started.");
            }
        }
    }
}
