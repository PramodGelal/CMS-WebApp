using Authentication.Data;
using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;


        //DI constructor to inject the ApplicationDbContext
        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Method to get all students from the database
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        // Method to get a student by their ID
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<int> GetStudentCountAsync()
        {
            return await _context.Students.CountAsync();
        }
    }
}