using Authentication.Models;

namespace Authentication.Services.Admin
{
    public interface IViewService
    {

       Task <List<Student>> GetStudentDetailsAsync();
        Task<List<Student>> GetStudentDetailsBySemesterAsync(int semesterId);
        Task<List<Student>> GetStudentDetailsByCourseAsync(int courseId);
        Task <List<Course>> GetCoursesAsync();
        Task <List<Semester>> GetSemestersAsync();
        Task<List<Semester>> GetSemestersByCourseIdAsync(int courseId);
    }
}
