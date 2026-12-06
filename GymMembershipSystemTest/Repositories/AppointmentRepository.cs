using GymMembershipSystemTest.Data;
using GymMembershipSystemTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipSystemTest.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync(AppointmentStatus? status)
        {
            var appointments = _context.Appointments
                .Include(a => a.Location)
                .Include(a => a.Member)
                .Include(a => a.PersonalTrainer)
                .AsQueryable();

            if (status != null)
            {
                appointments = appointments.Where(a => a.Status == status);
            }

            return await appointments.OrderByDescending(a => a.AppointmentDate).ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _context.Appointments.FindAsync(id);
        }

        public async Task<Appointment?> GetAppointmentDetailsAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Location)
                .Include(a => a.Member)
                .Include(a => a.PersonalTrainer)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appointment> AddAppointmentAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Appointments.AnyAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Appointment>> GetActiveAppointmentsBetweenAsync(DateTime from, DateTime to)
        {
            return await _context.Appointments
                .Where(a => a.AppointmentDate > from
                         && a.AppointmentDate < to
                         && a.Status != AppointmentStatus.Cancelled)
                .ToListAsync();
        }

        public async Task<int> CancelScheduledAppointmentsForMemberAsync(int memberId, DateTime from)
        {
            var appointments = await _context.Appointments
                .Where(a => a.MemberId == memberId
                         && a.Status == AppointmentStatus.Scheduled
                         && a.AppointmentDate >= from)
                .ToListAsync();

            foreach (var appointment in appointments)
            {
                appointment.Status = AppointmentStatus.Cancelled;
            }

            await _context.SaveChangesAsync();
            return appointments.Count;
        }
    }
}
