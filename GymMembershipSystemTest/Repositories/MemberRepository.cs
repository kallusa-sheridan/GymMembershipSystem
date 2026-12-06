using GymMembershipSystemTest.Data;
using GymMembershipSystemTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipSystemTest.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _context;

        public MemberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _context.Members.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }

        public async Task<Member?> GetMemberWithAppointmentsAsync(int id)
        {
            return await _context.Members
                .Include(m => m.Appointments!)
                    .ThenInclude(a => a.PersonalTrainer)
                .Include(m => m.Appointments!)
                    .ThenInclude(a => a.Location)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task UpdateMemberAsync(Member member)
        {
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return false;
            }
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Members.AnyAsync(m => m.Id == id);
        }

        public async Task<bool> HasAppointmentsAsync(int id)
        {
            return await _context.Appointments.AnyAsync(a => a.MemberId == id);
        }
    }
}
