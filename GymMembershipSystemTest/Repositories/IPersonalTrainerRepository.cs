using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Repositories
{
    public interface IPersonalTrainerRepository
    {
        Task<IEnumerable<PersonalTrainer>> GetAllTrainersAsync();
        Task<PersonalTrainer?> GetTrainerByIdAsync(int id);
        Task<PersonalTrainer?> GetTrainerWithAppointmentsAsync(int id);
        Task<PersonalTrainer> AddTrainerAsync(PersonalTrainer trainer);
        Task UpdateTrainerAsync(PersonalTrainer trainer);
        Task<bool> DeleteTrainerAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasAppointmentsAsync(int id);
    }
}
