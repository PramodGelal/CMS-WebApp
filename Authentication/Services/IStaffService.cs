using Authentication.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Authentication.Services
{
    public interface IStaffService
    {
        // CREATE
        Task<Staff> CreateStaffAsync(Staff staff);

        // READ
        Task<int> GetStaffCountAsync();

        // UPDATE
        Task<Staff?> UpdateStaffAsync(int id, Staff staff, string? newRole = null);

        // DELETE
        Task<Staff?> DeleteStaff(int id);

        Task<IEnumerable<SelectListItem>> GetUsersAsync();
        Task<List<Staff>> GetAllStaffAsync();
        Task<Staff?> GetByIdAsync(int id);

        // ROLES
        Task<IEnumerable<SelectListItem>> GetStaffRolesAsync();
        Task<string?> GetStaffRoleAsync(Staff staff);
    }
}