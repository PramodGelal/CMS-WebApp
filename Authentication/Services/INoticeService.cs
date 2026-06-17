using Authentication.Models;

namespace Authentication.Services
{
    public interface INoticeService
    {
        Task<List<Notice>> GetAllNoticesAsync();
        Task<List<Notice>> GetActiveNoticesAsync();
        Task<Notice?> GetNoticeByIdAsync(int id);
        Task CreateNoticeAsync(Notice notice);
        Task UpdateNoticeAsync(Notice notice);
        Task DeleteNoticeAsync(int id);
    }
}