using Microsoft.AspNetCore.Mvc;
using Authentication.Services;
using Authentication.ViewModels;

namespace Authentication.Controllers
{
    public class StudentController : Controller
    {

        //Inject Services
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        //Calling Service to get all students and pass to the view
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return View(students);
        }

        //Calling Student Count Service and pass to the view
        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new StudentDataViewModel
            {
                TotalStudents = await _studentService.GetStudentCountAsync()
            };

            return View(viewModel);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
