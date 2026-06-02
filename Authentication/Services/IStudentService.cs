using Authentication.Models;

namespace Authentication.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();

        Task<Student?> GetStudentByIdAsync(int id);

        Task<int> GetStudentCountAsync();
    }
}
