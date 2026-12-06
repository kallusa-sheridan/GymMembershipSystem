using GymMembershipSystemTest.Models;

namespace GymMembershipSystemTest.Services
{
    public interface ILocationService
    {
        Task<IEnumerable<Location>> GetAllLocationsAsync();
        Task<Location?> GetLocationByIdAsync(int id);
        Task<Location> AddLocationAsync(Location location);
        Task<Location?> UpdateLocationAsync(int id, Location location);
        Task<bool> DeleteLocationAsync(int id);
    }
}
