using Authentication.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Authentication.Services
{
    //Staff Service Interface
    public interface IStaffService
    {

        // CREATE
        Task<Staff> CreateStaffAsync(Staff staff);
        Task<int> GetStaffCountAsync();

        Task<List<Staff>> GetAllStaffAsync();

        Task<Staff> GetByIdAsync(int id);

        Task<Staff> DeleteStaff(int id);

        Task<IEnumerable<SelectListItem>> GetStaffRolesAsync();

    }
}
