using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Repositories
{
    public interface ILocationRepository
    {
        Task<IEnumerable<Location>> GetAllLocationsAsync();
        Task<Location?> GetLocationByIdAsync(int id);
        Task<Location> AddLocationAsync(Location location);
        Task UpdateLocationAsync(Location location);
        Task<bool> DeleteLocationAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> RoomExistsAsync(string branchName, string room, int excludeLocationId);
        Task<bool> HasAppointmentsAsync(int id);
    }
}
