using GymMembershipSystemTest.Data;
using GymMembershipSystemTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipSystemTest.Repositories
{
    public class PersonalTrainerRepository : IPersonalTrainerRepository
    {
        private readonly AppDbContext _context;

        public PersonalTrainerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PersonalTrainer>> GetAllTrainersAsync()
        {
            return await _context.PersonalTrainers.OrderBy(t => t.Name).ToListAsync();
        }

        public async Task<PersonalTrainer?> GetTrainerByIdAsync(int id)
        {
            return await _context.PersonalTrainers.FindAsync(id);
        }

        public async Task<PersonalTrainer?> GetTrainerWithAppointmentsAsync(int id)
        {
            return await _context.PersonalTrainers
                .Include(t => t.Appointments!)
                    .ThenInclude(a => a.Member)
                .Include(t => t.Appointments!)
                    .ThenInclude(a => a.Location)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<PersonalTrainer> AddTrainerAsync(PersonalTrainer trainer)
        {
            _context.PersonalTrainers.Add(trainer);
            await _context.SaveChangesAsync();
            return trainer;
        }

        public async Task UpdateTrainerAsync(PersonalTrainer trainer)
        {
            _context.PersonalTrainers.Update(trainer);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteTrainerAsync(int id)
        {
            var trainer = await _context.PersonalTrainers.FindAsync(id);
            if (trainer == null)
            {
                return false;
            }
            _context.PersonalTrainers.Remove(trainer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PersonalTrainers.AnyAsync(t => t.Id == id);
        }

        public async Task<bool> HasAppointmentsAsync(int id)
        {
            return await _context.Appointments.AnyAsync(a => a.PersonalTrainerId == id);
        }
    }
}
