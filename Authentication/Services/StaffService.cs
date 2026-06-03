using Authentication.Data;
using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services
{
    public class StaffService : IStaffService
    {
        private readonly ApplicationDbContext _context;

        public StaffService(ApplicationDbContext context)
        {
            _context = context;
        }


        // Method to get the total count of staff members
        // Async Method , returns <int> 
        public async Task<int> GetStaffCountAsync()
        {
            return await _context.Staffs.CountAsync();
        }

        public async Task<List<Staff>> GetAllStaffAsync()
        {
            return await _context.Staffs
                .Include(s => s.StaffRole) // Eager load the related Role data
                .AsNoTracking() // Improves performance for read-only queries
                .ToListAsync();
        }

        public async  Task<Staff?> GetByIdAsync(int id)
        {
             return await _context.Staffs
                .Include(s => s.StaffRole) // Eager load the related Role data
            .AsNoTracking() // Improves performance for read-only queries
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
