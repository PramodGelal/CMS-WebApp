using Authentication.Data;
using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services
{
    public class NoticeService : INoticeService
    {
        private readonly ApplicationDbContext _context;

        public NoticeService(ApplicationDbContext _context)
        {
            this._context = _context;
        }

        public async Task<List<Notice>> GetAllNoticesAsync()
        {
            return await _context.Notices
                .Include(n => n.CreatedBy)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Notice>> GetActiveNoticesAsync()
        {
            return await _context.Notices
                .Include(n => n.CreatedBy)
                .Where(n => n.IsActive && (n.ExpiresAt == null || n.ExpiresAt >= DateTime.UtcNow))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<Notice?> GetNoticeByIdAsync(int id)
        {
            return await _context.Notices
                .Include(n => n.CreatedBy)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task CreateNoticeAsync(Notice notice)
        {
            _context.Notices.Add(notice);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateNoticeAsync(Notice notice)
        {
            _context.Notices.Update(notice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNoticeAsync(int id)
        {
            var notice = await _context.Notices.FindAsync(id);
            if (notice != null)
            {
                _context.Notices.Remove(notice);
                await _context.SaveChangesAsync();
            }
        }
    }
}