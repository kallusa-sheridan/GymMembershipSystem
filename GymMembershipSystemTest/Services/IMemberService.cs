using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<IEnumerable<Member>> GetActiveMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member?> GetMemberDetailsAsync(int id);
        Task<Member> AddMemberAsync(Member member);
        Task<Member?> UpdateMemberAsync(int id, Member member);
        Task<bool> DeleteMemberAsync(int id);

        //freeze and cancel return the number of appointments that got cancelled
        Task<int> FreezeMembershipAsync(int id);
        Task ReactivateMembershipAsync(int id);
        Task<int> CancelMembershipAsync(int id);
    }
}
