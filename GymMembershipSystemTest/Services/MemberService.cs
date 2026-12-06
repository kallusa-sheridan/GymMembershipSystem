using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;

namespace GymMembershipSystemTest.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IAppointmentRepository _appointmentRepo;

        public MemberService(IMemberRepository memberRepo, IAppointmentRepository appointmentRepo)
        {
            _memberRepo = memberRepo;
            _appointmentRepo = appointmentRepo;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _memberRepo.GetAllMembersAsync();
        }

        public async Task<IEnumerable<Member>> GetActiveMembersAsync()
        {
            var members = await _memberRepo.GetAllMembersAsync();
            return members.Where(m => m.Status == MemberStatus.Active);
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _memberRepo.GetMemberByIdAsync(id);
        }

        public async Task<Member?> GetMemberDetailsAsync(int id)
        {
            return await _memberRepo.GetMemberWithAppointmentsAsync(id);
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            ValidateMember(member);

            //Business Rule 3: fee is based on the membership type
            member.Fee = GetFee(member.MembershipType);
            member.Status = MemberStatus.Active;

            return await _memberRepo.AddMemberAsync(member);
        }

        public async Task<Member?> UpdateMemberAsync(int id, Member member)
        {
            if (id != member.Id)
            {
                throw new ArgumentException("Member ID mismatch.");
            }
            ValidateMember(member);

            var existingMember = await _memberRepo.GetMemberByIdAsync(id);
            if (existingMember == null)
            {
                return null;
            }
            if (existingMember.Status == MemberStatus.Cancelled)
            {
                throw new ArgumentException("A cancelled membership cannot be edited.");
            }

            //status is changed with freeze/reactivate/cancel, not here
            existingMember.Name = member.Name;
            existingMember.MembershipType = member.MembershipType;
            existingMember.Fee = GetFee(member.MembershipType);
            existingMember.JoinDate = member.JoinDate;

            await _memberRepo.UpdateMemberAsync(existingMember);
            return existingMember;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            //dont delete members that have appointments (reports use them)
            if (await _memberRepo.HasAppointmentsAsync(id))
            {
                throw new ArgumentException("This member has appointment history and cannot be deleted. Cancel the membership instead.");
            }
            return await _memberRepo.DeleteMemberAsync(id);
        }

        public async Task<int> FreezeMembershipAsync(int id)
        {
            var member = await GetExistingMemberAsync(id);
            if (member.Status != MemberStatus.Active)
            {
                throw new ArgumentException($"Only active memberships can be frozen. This membership is {member.Status}.");
            }

            member.Status = MemberStatus.Frozen;
            await _memberRepo.UpdateMemberAsync(member);

            //cancel their upcoming appointments
            return await _appointmentRepo.CancelScheduledAppointmentsForMemberAsync(id, DateTime.Now);
        }

        public async Task ReactivateMembershipAsync(int id)
        {
            var member = await GetExistingMemberAsync(id);
            if (member.Status != MemberStatus.Frozen)
            {
                throw new ArgumentException($"Only frozen memberships can be reactivated. This membership is {member.Status}.");
            }

            member.Status = MemberStatus.Active;
            await _memberRepo.UpdateMemberAsync(member);
        }

        public async Task<int> CancelMembershipAsync(int id)
        {
            var member = await GetExistingMemberAsync(id);
            if (member.Status == MemberStatus.Cancelled)
            {
                throw new ArgumentException("This membership is already cancelled.");
            }

            member.Status = MemberStatus.Cancelled;
            await _memberRepo.UpdateMemberAsync(member);

            //cancel their upcoming appointments
            return await _appointmentRepo.CancelScheduledAppointmentsForMemberAsync(id, DateTime.Now);
        }

        private async Task<Member> GetExistingMemberAsync(int id)
        {
            var member = await _memberRepo.GetMemberByIdAsync(id);
            if (member == null)
            {
                throw new ArgumentException("Member not found.");
            }
            return member;
        }

        //monthly fee for each membership type
        private static decimal GetFee(MembershipType type)
        {
            switch (type)
            {
                case MembershipType.Student:
                    return 19.99m;
                case MembershipType.Basic:
                    return 29.99m;
                case MembershipType.Standard:
                    return 49.99m;
                case MembershipType.Premium:
                    return 79.99m;
                default:
                    throw new ArgumentException($"'{type}' is not a valid membership type.");
            }
        }

        private static void ValidateMember(Member member)
        {
            if (!Enum.IsDefined(member.MembershipType))
            {
                throw new ArgumentException($"'{member.MembershipType}' is not a valid membership type.");
            }
            if (member.JoinDate.Date > DateTime.Today)
            {
                throw new ArgumentException("Join date cannot be in the future.");
            }
        }
    }
}
