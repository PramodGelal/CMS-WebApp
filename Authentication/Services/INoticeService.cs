using Authentication.Models;

namespace Authentication.Services
{
    public interface INoticeService
    {
        Task<List<Notice>> GetAllNoticesAsync();
        Task<List<Notice>> GetActiveNoticesAsync();
        Task<Notice?> GetNoticeByIdAsync(int id);
        Task CreateNoticeAsync(Notice notice, string userId);
        Task UpdateNoticeAsync(Notice notice, string userId);
        Task DeleteNoticeAsync(int id);
    }
}