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

        public async Task<IActionResult> Index() 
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

            ViewBag.Course = _db.Courses.Include(c => c.Semesters).ToList();
            ViewBag.Subject=_db.Subjects.ToList();


            return View();
        }

        [HttpPost]
        public IActionResult CreateCourseAndSemester(CourseSemesterViewModel model)
        {
            // VALIDATION
            if (!ModelState.IsValid)
            {
                ViewBag.Course = _db.Courses
                    .Include(c => c.Semesters)
                    .ThenInclude(s => s.Subjects)
                    .ToList();

                ViewBag.Subject = _db.Subjects.ToList();

                return View(model);
            }

            // DUPLICATE COURSE CHECK
            if (_db.Courses.Any(c => c.Name == model.CourseName))
            {
                TempData["Failstudent"] = "Course already exists";

                ViewBag.Course = _db.Courses
                    .Include(c => c.Semesters)
                    .ThenInclude(s => s.Subjects)


                    .ToList();

                ViewBag.Subject = _db.Subjects.ToList();

                return View(model);
            }

            // CREATE COURSE
            var course = new Course
            {
                Name = model.CourseName,
                Semesters = new List<Semester>()
            };

            // LOOP THROUGH SEMESTERS
            for (int i = 0; i < model.SemesterNames.Count; i++)
            {

                string subjectKey = $"SelectedSubjects_{i + 1}";

                List<Subject> selectedSubjects =
                    new List<Subject>();

                // CHECK IF FORM CONTAINS SUBJECTS
                if (Request.Form.ContainsKey(subjectKey))
                {
                    // GET IDS
                    var ids = Request.Form[subjectKey]
                        .Select(int.Parse)
                        .ToList();

                    // FETCH SUBJECTS FROM DATABASE
                    selectedSubjects = _db.Subjects
                        .Where(s => ids.Contains(s.Id))
                        .ToList();
                }

                // CREATE SEMESTER
                var semester = new Semester
                {
                    Name = model.SemesterNames[i],

                    Subjects = selectedSubjects
                };

                course.Semesters.Add(semester);
            }

            // SAVE
            _db.Courses.Add(course);

            _db.SaveChanges();

            TempData["Success"] =
                "Course and semesters created successfully";

            return RedirectToAction(
                "CreateCourseAndSemester");
        }
        public async Task<IActionResult> StaffData()
        {
            var staff = await _db.Staffs.ToListAsync();
            return View(staff);
        }

        //For Students Data
        [HttpGet]
        public IActionResult StudentData(int count = 10)
        {
            ViewBag.Student = _db.Students.Include(s => s.guardian).Take(count).ToList();
            ViewBag.Course = _db.Courses.ToList();
            ViewBag.TotalStudents = _db.Students.Count(); //counts all rows in students
            ViewData["Count"] = count;
            return View();
        }
        [HttpPost]
        public IActionResult StudentData(Student student)
        {

            ViewBag.Student = _db.Students.Include(s => s.guardian).Include(s=>s.Course).ToList();
            ViewBag.Course = _db.Courses.ToList();
            if (ModelState.IsValid)
            {

                _db.Students.Add(student);
                _db.SaveChanges();
                return RedirectToAction("StudentData");
            }

            return View(student);
        }

        [HttpGet]
        public IActionResult EditStudentData(int id)
        {
            var student = _db.Students.Include(s => s.guardian).FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            return Json(student);
        }

        [HttpPost]
        public IActionResult EditStudentData(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(student);
                _db.SaveChanges();
                TempData["Success"] = "Student updated successfully";
                return RedirectToAction("StudentData");
            }
            return RedirectToAction("StudentData");
        }

        [HttpGet]
        public IActionResult CreateSubject()
        {

            ViewBag.Subjectbag = _db.Subjects.ToList();

            return View();
        }
        [HttpPost]
        public IActionResult CreateSubject(Subject subject)
        {

            ViewBag.Subjectbag = _db.Subjects.ToList();

            if (!ModelState.IsValid)
            {

                return View(subject);

            }

            if (_db.Subjects.Any(s=>s.SubjectCode==subject.SubjectCode))
            {

                ModelState.AddModelError("SubjectCode", "Subject code already exists.");
                TempData["Failed"] = "SubjectCode is already created";
                return View(subject);

            }
            _db.Subjects.Add(subject);
          var result=  _db.SaveChanges();
            if (result > 0)
            {
                TempData["Success"] = "Subject created successfully";
            }


            return RedirectToAction("CreateSubject");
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

        [HttpPost]
        public IActionResult DeleteStudentData(int id) { 
        

            var data=_db.Students.Find(id);
            if (data != null) {

                _db.Students.Remove(data);
                _db.SaveChanges();
                TempData["Success"] = "Successfully Deteled id " + data.Name;
            }
            else
            {
                TempData["Failed"] = "Id Not Found ";

            }


            ViewBag.Student = _db.Students.Include(s => s.guardian).Include(s => s.Course).ToList();
            ViewBag.Course = _db.Courses.ToList();

            return RedirectToAction("StudentData");
           
        
        
        }





    }
}