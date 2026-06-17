using Authentication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Authentication.Data;

namespace Authentication.ViewModels
{
    public class LibraryViewModel : Controller
    {
        public List<Course> Courses { get; set; } = new List<Course>();


        public IActionResult Index()
        {
            return View();
        }
    }
}
