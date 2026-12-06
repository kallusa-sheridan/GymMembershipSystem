using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Services
{
    public interface IPersonalTrainerService
    {
        Task<IEnumerable<PersonalTrainer>> GetAllTrainersAsync();
        Task<PersonalTrainer?> GetTrainerByIdAsync(int id);
        Task<PersonalTrainer?> GetTrainerDetailsAsync(int id);
        Task<PersonalTrainer> AddTrainerAsync(PersonalTrainer trainer);
        Task<PersonalTrainer?> UpdateTrainerAsync(int id, PersonalTrainer trainer);
        Task<bool> DeleteTrainerAsync(int id);
    }
}
