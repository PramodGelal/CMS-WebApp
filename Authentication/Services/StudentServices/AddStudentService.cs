using Authentication.Data;
using Authentication.Models;
using Authentication.Services.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services.StudentServices
{
    public class AddStudentService: IAddStudentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailSender _emailSender;
        private readonly IUserService _userService;

        private readonly UserManager<IdentityUser> _userManager;
        public AddStudentService(ApplicationDbContext db, IEmailSender emailSender, IUserService userService, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _emailSender = emailSender;
            _userService = userService;
            _userManager = userManager;
        }
        public async Task<ServiceResult> AddStudent(Student student)
        {
            Random random = new Random();
            var password = "Student@" + random.Next(100, 1000);
          student.Batchs = DateTime.Now.Year;


            var result = await _userService.CreateUserAsync(student.Email, password, "User");
            if (result.Success)
            {

                await _emailSender.SendEmailAsync(
           student.Email, "App login Detail", "Hello " + student.Name + " your app login detail is " + " username : " + student.Email + " Password: " + password);
                var course = _db.Courses.Include(c => c.Semesters).ThenInclude(s => s.Subjects).FirstOrDefault(c => c.Id == student.CourseId);

                if (course != null)
                {
                    student.Subjects = course.Semesters
                        .SelectMany(s => s.Subjects)
                        .ToList();
                }
                student.SemesterId = course.Semesters.First().Id;
                var user=await _userManager.FindByEmailAsync(student.Email);
                student.userId = user.Id;

                _db.Students.Add(student);
                _db.SaveChanges();
            }
            else
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = result.Message
                };
            }




            return await Task.FromResult(new ServiceResult
            {
                Success = true,
                Message = "Student added successfully."
            });

        }
    }
}
