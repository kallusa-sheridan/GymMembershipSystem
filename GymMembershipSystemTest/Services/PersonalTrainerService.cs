using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;

namespace GymMembershipSystemTest.Services
{
    public class PersonalTrainerService : IPersonalTrainerService
    {
        private readonly IPersonalTrainerRepository _trainerRepo;

        public PersonalTrainerService(IPersonalTrainerRepository trainerRepo)
        {
            _trainerRepo = trainerRepo;
        }

        public async Task<IEnumerable<PersonalTrainer>> GetAllTrainersAsync()
        {
            return await _trainerRepo.GetAllTrainersAsync();
        }

        public async Task<PersonalTrainer?> GetTrainerByIdAsync(int id)
        {
            return await _trainerRepo.GetTrainerByIdAsync(id);
        }

        public async Task<PersonalTrainer?> GetTrainerDetailsAsync(int id)
        {
            return await _trainerRepo.GetTrainerWithAppointmentsAsync(id);
        }

        public async Task<PersonalTrainer> AddTrainerAsync(PersonalTrainer trainer)
        {
            return await _trainerRepo.AddTrainerAsync(trainer);
        }

        public async Task<PersonalTrainer?> UpdateTrainerAsync(int id, PersonalTrainer trainer)
        {
            if (id != trainer.Id)
            {
                throw new ArgumentException("Trainer ID mismatch.");
            }

            var existingTrainer = await _trainerRepo.GetTrainerByIdAsync(id);
            if (existingTrainer == null)
            {
                return null;
            }

            existingTrainer.Name = trainer.Name;
            existingTrainer.SessionFee = trainer.SessionFee;

            await _trainerRepo.UpdateTrainerAsync(existingTrainer);
            return existingTrainer;
        }

        public async Task<bool> DeleteTrainerAsync(int id)
        {
            //cant delete a trainer that has appointments
            if (await _trainerRepo.HasAppointmentsAsync(id))
            {
                throw new ArgumentException("This trainer has appointment history and cannot be deleted.");
            }
            return await _trainerRepo.DeleteTrainerAsync(id);
        }
    }
}
