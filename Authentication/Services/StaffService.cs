    using Authentication.Data;
using Authentication.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public async Task<IEnumerable<SelectListItem>> GetStaffRolesAsync()
        {
            var roles = await _context.StaffRoles.ToListAsync();
            return roles.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });
        }


        //CREATE STAFF

        public async Task<Staff> CreateStaffAsync(Staff staff)
        {
            _context.Staffs.Add(staff);
            await _context.SaveChangesAsync();
            return staff;
        }


        //UPDATE STAFF

        public async Task<Staff?> UpdateStaffAsync(int id, Staff updatedStaff)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null)
            {
                return null;
            }
            staff.Name = updatedStaff.Name;
            staff.Email = updatedStaff.Email;
            staff.PhoneNumber = updatedStaff.PhoneNumber;
            staff.Address = updatedStaff.Address;
            staff.DateOfJoining = updatedStaff.DateOfJoining;
            staff.Salary = updatedStaff.Salary;
            staff.IsActive = updatedStaff.IsActive;
            staff.StaffRoleId = updatedStaff.StaffRoleId;
            await _context.SaveChangesAsync();
            return staff;
        }

        //DELETE STAFF
        public async Task<Staff?> DeleteStaff(int id)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null)
            {
                return null;
            }
            _context.Staffs.Remove(staff);
            await _context.SaveChangesAsync();
            return staff;
        }
    }
}
