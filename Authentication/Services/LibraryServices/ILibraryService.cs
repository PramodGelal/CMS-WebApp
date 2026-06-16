using Authentication.Models;

namespace Authentication.Services.LibraryServices
{
    public interface ILibraryService
    {
        Task<List<Semester>> GetSemestersByCourseAsync(int courseId);
        Task<List<Subject>> GetSubjectsBySemesterAsync(int semesterId);
        Task<List<Book>> GetBooksBySubjectAsync(int subjectId);

        // CRUD
        Task<Book?> GetBookByIdAsync(int id);
        Task AddBookAsync(Book book, int subjectId);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
    }
}
