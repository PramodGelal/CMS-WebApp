using Authentication.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TeacherController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Results()
        {
            ViewBag.Courses = _db.Courses.Include(c => c.Semesters).ThenInclude(s => s.Subjects).Include(c => c.Students).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult GetSemesterByCourse(int courseId)
        {
            var semesters = _db.Semesters.Where(s => s.CourseId == courseId).ToList();
            return Json(semesters);
        }
    }
}
