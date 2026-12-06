using GymMembershipSystemTest.Data;
using GymMembershipSystemTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipSystemTest.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _context;

        public LocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync()
        {
            return await _context.Locations
                .OrderBy(l => l.BranchName)
                .ThenBy(l => l.Room)
                .ToListAsync();
        }

        public async Task<Location?> GetLocationByIdAsync(int id)
        {
            return await _context.Locations.FindAsync(id);
        }

        public async Task<Location> AddLocationAsync(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task UpdateLocationAsync(Location location)
        {
            _context.Locations.Update(location);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteLocationAsync(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return false;
            }
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Locations.AnyAsync(l => l.Id == id);
        }

        public async Task<bool> RoomExistsAsync(string branchName, string room, int excludeLocationId)
        {
            return await _context.Locations.AnyAsync(l =>
                l.BranchName == branchName && l.Room == room && l.Id != excludeLocationId);
        }

        public async Task<bool> HasAppointmentsAsync(int id)
        {
            return await _context.Appointments.AnyAsync(a => a.LocationId == id);
        }
    }
}
