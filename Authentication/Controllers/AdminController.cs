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
        public IActionResult CreateCourseAndSemester()
        {
<<<<<<< HEAD
=======
            ViewBag.Course = _db.Courses.Include(c => c.Semesters).ToList();

>>>>>>> pramod
            return View();
        }

        [HttpPost]
        public IActionResult CreateCourseAndSemester(CourseSemesterViewModel model)
        {
            if (!ModelState.IsValid)
            { 
            return View(model);

            }

                var course = new Course
                {
                    Name = model.CourseName,
                    Semesters = model.SemesterName.Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => new Semester
            {
                Name = x
            }).ToList()


                };
                _db.Courses.Add(course);
                _db.SaveChanges();

            // check duplicate course
            if (_db.Courses.Any(c => c.Name == model.CourseName))
            {
                ModelState.AddModelError("CourseName", "Course name already exists.");
                return View(model);
            }
       

<<<<<<< HEAD
            return View(model);
         }
=======
             var course = new Course
            {
                Name = model.CourseName,

                Semesters = model.SemesterNames?
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => new Semester
                    {
                        Name = x
                    })
                    .ToList()
            };

            _db.Courses.Add(course);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
>>>>>>> pramod

        /*--------------------------------------------------------------------------*/
        public async Task<IActionResult> StaffData()
        {
            var staff = await _db.Staffs.ToListAsync();
            return View(staff);
        }

        /*-----------------------------------------------------------------------*/
        //For Students Data
        [HttpGet]
        public IActionResult StudentData()
        {
            return View();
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