using Authentication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult CreateCourse() {  
            return View(); }
        [HttpPost]
        public IActionResult CreateCourse(Course course)
        {

            if (ModelState.IsValid) {
                return RedirectToPage("index");
            
            }
            return View();
        }


        /*-----------------------------------------------------------------------*/
        //For Students Data
        [HttpGet]

        //For Students Data
        public IActionResult StudentData()
        {
            return View();
        }
    }
}
