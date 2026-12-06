using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;

namespace GymMembershipSystemTest.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepo;

        public LocationService(ILocationRepository locationRepo)
        {
            _locationRepo = locationRepo;
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync()
        {
            return await _locationRepo.GetAllLocationsAsync();
        }

        public async Task<Location?> GetLocationByIdAsync(int id)
        {
            return await _locationRepo.GetLocationByIdAsync(id);
        }

        public async Task<Location> AddLocationAsync(Location location)
        {
            await EnsureRoomIsUniqueAsync(location);
            return await _locationRepo.AddLocationAsync(location);
        }

        public async Task<Location?> UpdateLocationAsync(int id, Location location)
        {
            if (id != location.Id)
            {
                throw new ArgumentException("Location ID mismatch.");
            }

            var existingLocation = await _locationRepo.GetLocationByIdAsync(id);
            if (existingLocation == null)
            {
                return null;
            }
            await EnsureRoomIsUniqueAsync(location);

            existingLocation.BranchName = location.BranchName;
            existingLocation.Room = location.Room;

            await _locationRepo.UpdateLocationAsync(existingLocation);
            return existingLocation;
        }

        public async Task<bool> DeleteLocationAsync(int id)
        {
            //cant delete a room that has appointments
            if (await _locationRepo.HasAppointmentsAsync(id))
            {
                throw new ArgumentException("This room has appointment history and cannot be deleted.");
            }
            return await _locationRepo.DeleteLocationAsync(id);
        }

        //same room name cant be in a branch twice
        private async Task EnsureRoomIsUniqueAsync(Location location)
        {
            if (await _locationRepo.RoomExistsAsync(location.BranchName, location.Room, location.Id))
            {
                throw new ArgumentException($"{location.BranchName} already has a room called '{location.Room}'.");
            }
        }
    }
}
