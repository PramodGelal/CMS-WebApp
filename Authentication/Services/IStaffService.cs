using Authentication.Models;

namespace Authentication.Services
{
    //Staff Service Interface
    public interface IStaffService
    {
        Task<int> GetStaffCountAsync();

        Task<List<Staff>> GetAllStaffAsync();

        Task<Staff> GetByIdAsync(int id);
    }
}
