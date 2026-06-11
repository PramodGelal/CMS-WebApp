using Microsoft.AspNetCore.Mvc;
using Authentication.Services;
using Authentication.ViewModels;

namespace Authentication.Controllers
{
    public class StudentController : Controller
    {

     

        public StudentController()
        {
        
        }

        //Calling Service to get all students and pass to the view
        public async Task<IActionResult> GetAllStudents()
        {
           
            return View();
        }
        public IActionResult ChnageProfile(int Id)
        {

            return View();
        }
        //Calling Student Count Service and pass to the view
        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new StudentDataViewModel
            {
             
            };

            return View(viewModel);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
