using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member?> GetMemberWithAppointmentsAsync(int id);
        Task<Member> AddMemberAsync(Member member);
        Task UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasAppointmentsAsync(int id);
    }
}
