
using Authentication.Data;
using Authentication.Models;
using Authentication.Services.LibraryServices;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly ApplicationDbContext _context;

        public LibraryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Semester>> GetSemestersByCourseAsync(int courseId)
        {
            return await _context.Semesters
                .Where(s => s.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<List<Subject>> GetSubjectsBySemesterAsync(int semesterId)
        {
            return await _context.Subjects
                .Where(s => s.SemesterId == semesterId)
                .ToListAsync();
        }

        public async Task<List<Book>> GetBooksBySubjectAsync(int subjectId)
        {
            return await _context.Books
                .Where(b => b.Subjects.Any(s => s.Id == subjectId))
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Subjects)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddBookAsync(Book book, int subjectId)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject != null)
            {
                book.Subjects.Add(subject);
            }
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
    }
}