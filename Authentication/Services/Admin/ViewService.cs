using Authentication.Data;
using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services.Admin
{
    public class ViewService : IViewService
    {
        private readonly ApplicationDbContext _db;

        public ViewService(ApplicationDbContext db)
        {
            _db = db;   
        }

        public async Task<List<Course>> GetCoursesAsync()
        {
            var course=await _db.Courses.ToListAsync();
            return course;
        }

        public async Task<List<Semester>> GetSemestersAsync()
        {
            var sem=await _db.Semesters.ToListAsync();
            return sem;
        }

        public async Task<List<Semester>> GetSemestersByCourseIdAsync(int courseId)
        {var sem =await _db.Semesters.Where(s=>s.CourseId == courseId).ToListAsync();
            return sem;
        }

        public async Task<List<Student>> GetStudentDetailsAsync()
        {
            var student =  await _db.Students.ToListAsync();
            
            return student;
        }

        public async Task<List<Student>> GetStudentDetailsByCourseAsync(int courseId)
        {
            var student = await _db.Students
                .Include(s => s.Course)
                .Where(s => s.CourseId == courseId)
                .ToListAsync();

            return student;
        }

        public async Task<List<Student>> GetStudentDetailsBySemesterAsync(int semesterId)
        {
            var student = await _db.Students
                .Where(s=>s.SemesterId== semesterId)
                .ToListAsync() ;

            return student;
        }

    }
}
