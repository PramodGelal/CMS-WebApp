using Authentication.Data;
using Authentication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services
{
    public class StaffService : IStaffService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StaffService(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<int> GetStaffCountAsync()
        {
            return await _context.Staffs.CountAsync();
        }

        // Gets a specific staff member by ID, 
        public async Task<Staff?> GetByIdAsync(int id)
        {
            return await _context.Staffs
                .Include(s => s.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Gets all Identity roles as a dropdown list
        public async Task<IEnumerable<SelectListItem>> GetStaffRolesAsync()
        {
            return await _roleManager.Roles
                .Select(r => new SelectListItem
                {
                    Value = r.Name,
                    Text = r.Name
                })
                .ToListAsync();
        }

        // Gets the role name of a specific staff member
        public async Task<string?> GetStaffRoleAsync(Staff staff)
        {
            if (staff.User == null) return null; //if staff doesn't exist
            //else
            var roles = await _userManager.GetRolesAsync(staff.User);
            return roles.FirstOrDefault();
        }

        // CREATE : New Staff Row + Identity User Creation + Role Assignment
        public async Task<Staff> CreateStaffAsync(Staff staff)
        {
            _context.Staffs.Add(staff);
            await _context.SaveChangesAsync();
            return staff;
        }

        // READ : Get All Staff with their associated Identity User details
        public async Task<List<Staff>> GetAllStaffAsync()
        {
            return await _context.Staffs
                .Include(s => s.User)     // To fetch user details like email thruogh user ID
                .AsNoTracking()
                .ToListAsync();
        }

        // UPDATE : Syncs Email + Swaps Roles
        public async Task<Staff?> UpdateStaffAsync(int id, Staff updatedStaff, string? newRole = null)
        {
            var staff = await _context.Staffs
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return null;

            // Update Staff table fields
            staff.Name = updatedStaff.Name;
            staff.PhoneNumber = updatedStaff.PhoneNumber;
            staff.Address = updatedStaff.Address;
            staff.DateOfJoining = updatedStaff.DateOfJoining;
            staff.Salary = updatedStaff.Salary;
            staff.IsActive = updatedStaff.IsActive;

            // Update email on the Identity user
            if (staff.User != null && staff.User.Email != updatedStaff.User.Email)
            {
                staff.User.Email = updatedStaff.User.Email;
                staff.User.UserName = updatedStaff.User.Email;
                staff.User.NormalizedEmail = updatedStaff.User.Email.ToUpper();
                staff.User.NormalizedUserName = updatedStaff.User.Email.ToUpper();
                await _userManager.UpdateAsync(staff.User);
            }

            // Update Identity role if a new one was passed
            if (staff.User != null && !string.IsNullOrEmpty(newRole))
            {
                var currentRoles = await _userManager.GetRolesAsync(staff.User);
                await _userManager.RemoveFromRolesAsync(staff.User, currentRoles);
                await _userManager.AddToRoleAsync(staff.User, newRole);
            }

            await _context.SaveChangesAsync();
            return staff;
        }

        // DELETE: Cascade Delete  (Staff + User)
        public async Task<Staff?> DeleteStaff(int id)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null) return null;

            // Cascade is configured in DbContext so deleting the User
            // will automatically delete the Staff row too
            if (staff.UserId != null)
            {
                var user = await _userManager.FindByIdAsync(staff.UserId);
                if (user != null)
                    await _userManager.DeleteAsync(user); // Staff row auto-deleted via cascade
            }
            else
            {
                _context.Staffs.Remove(staff);
                await _context.SaveChangesAsync();
            }

            return staff;
        }

        // Gets all Identity users who are not already staff members, for dropdown selection when creating new staff
        public async Task<IEnumerable<SelectListItem>> GetUsersAsync()
        {
            return await _context.Users
                .Where(u => !_context.Staffs.Any(s => s.UserId == u.Id)) // only users not already staff
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                })
                .ToListAsync();
        }
    }
}