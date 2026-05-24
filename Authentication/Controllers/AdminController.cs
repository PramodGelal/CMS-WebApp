using Authentication.Data;
using Authentication.Models;
using Authentication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        // CREATE COURSE
        [HttpGet]
        public IActionResult CreateCourse()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                _db.Courses.Add(course);
                _db.SaveChanges();


                return RedirectToAction("Index");
            }

            return View(course);
        }

        // CREATE SEMESTER
        [HttpGet]
        public IActionResult CreateSemester()
        {
            var model = new SemesterViewModel
            {
                Semester = new Semester
                {
                    Name = ""
                },
                Courses = _db.Courses.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult CreateSemester(SemesterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _db.Semesters.Add(model.Semester);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            model.Courses = _db.Courses.ToList();
            return View(model);
         }

        /*--------------------------------------------------------------------------*/
        public async Task<IActionResult> StaffData()
        {
            var staff = await _db.Staffs.ToListAsync();
            return View(staff);
        }

        /*-----------------------------------------------------------------------*/
        //For Students Data
        [HttpGet]

        //For Students Data
        public IActionResult StudentData()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddTeacher()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddTeacher(Teacher teacher)
        {
            if (ModelState.IsValid) { 
            
         await   _db.Teachers.AddAsync(teacher);

                return RedirectToAction("Index");
            }

            return View(course);
        }

        // CREATE SEMESTER
        [HttpGet]
        public IActionResult CreateSemester()
        {
            var model = new SemesterViewModel
            {
                Semester = new Semester
                {
                    Name = ""
                },
                Courses = _db.Courses.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult CreateSemester(SemesterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _db.Semesters.Add(model.Semester);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            model.Courses = _db.Courses.ToList();
            return View(model);
        }

        [HttpGet]
        public IActionResult AddSubject()
        {

            var course = _db.Courses.Include(c=>c.Semesters).ToList();

            ViewBag.Course = course;

            

            return View();
        }

        [HttpGet]
        public IActionResult AddTeacher()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddTeacher(Teacher teacher)
        {
            if (ModelState.IsValid) { 
            
         await   _db.Teachers.AddAsync(teacher);
                return RedirectToAction("Index");
            }
            return View();
        }




    }
}