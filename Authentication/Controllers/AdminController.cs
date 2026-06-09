using Authentication.Data;
using Authentication.Models;
using Authentication.Services;
using Authentication.Services.Account;
using Authentication.Services.Admin;
using Authentication.Services.StudentServices;
using Authentication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.FileSystemGlobbing;

namespace Authentication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly IAddStudentService _studentService;
        private readonly IUserService _userService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _db;
        private readonly IViewService _viewService;
        private readonly IMemoryCache _memoryCache;

        public AdminController(ApplicationDbContext db,
             IEmailSender emailSender,
             IViewService viewService,
             IAddStudentService studentService,
             IUserService userService,
             UserManager<IdentityUser> userManager,
             IMemoryCache memoryCache


            )
        {
            _memoryCache= memoryCache;
            _viewService= viewService;
            _userService = userService;
            _emailSender = emailSender;
            _userManager = userManager;
            _db = db;
            _studentService = studentService;
        }
        public async Task<IActionResult> Index() 
        {
            return View();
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

          
            var course = new Course
            {
                Name = model.CourseName,
                Semesters = new List<Semester>()
            };

   
            for (int i = 0; i < model.SemesterNames.Count; i++)
            {

                string subjectKey = $"SelectedSubjects_{i + 1}";

                List<Subject> selectedSubjects =
                    new List<Subject>();

                if (Request.Form.ContainsKey(subjectKey))
                {
                
                    var ids = Request.Form[subjectKey]
                        .Select(int.Parse)
                        .ToList();

                    selectedSubjects = _db.Subjects
                        .Where(s => ids.Contains(s.Id))
                        .ToList();
                }

        
                var semester = new Semester
                {
                    Name = model.SemesterNames[i],

                    Subjects = selectedSubjects
                };

                course.Semesters.Add(semester);
            }

       
            _db.Courses.Add(course);

            _db.SaveChanges();

            TempData["Success"] =
                "Course and semesters created successfully";

            return RedirectToAction(
                "CreateCourseAndSemester");
        }

        public async Task<IActionResult> StaffData()
        {
            var staff = await _db.Staffs.FirstOrDefaultAsync();   // to fetch staff records one by one
            return View(staff);
        }

        
        [HttpPost]
        public async Task<IActionResult> StaffData(Staff staff)
        {
            ViewBag.Staff = await _db.Staffs.Include(s => s.StaffRole).ToListAsync();
            ViewBag.StaffRoles = new SelectList(_db.StaffRoles.ToList(), "Id", "Name");

            if (ModelState.IsValid)
            {
                var userexist = await _userManager.FindByEmailAsync(staff.Email);
                if (userexist != null)
                {
                    ViewData["FormFailed"] = "Email already exists";
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View(staff);
                }
                if (staff.StaffRoleId == 4)
                {
                    
                    var user = new IdentityUser { UserName = staff.Email, Email = staff.Email };
                    Random random = new Random();
                    var password = "Staff@" + random.Next(100, 1000);
                    var result = await _userManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {

                        await _userManager.AddToRoleAsync(user, "Teacher");
                        await _emailSender.SendEmailAsync(
                   user.Email, "App login Detail", "Hello " + staff.Name + " your app login detail is " + " username : " + staff.Email + " Password: " + password);

                        _db.Staffs.Add(staff);
                        _db.SaveChanges();
                        return View(staff);
                    }
                }
                _db.Staffs.Add(staff);
                _db.SaveChanges();
                return View(staff);


            }
            return View(staff);
        }

       
        [HttpGet]
        public async Task<IActionResult> StaffData(int count = 10)
        {
            ViewBag.StaffRoles = new SelectList(_db.StaffRoles.ToList(), "Id", "Name");
            ViewBag.Staff = await _db.Staffs.Include(s => s.StaffRole).ToListAsync();
            ViewBag.Course = _db.Courses.ToList();
            ViewBag.TotalStaff = _db.Staffs.Count();
            ViewData["Count"] = count;
            return View();
        }

   

        [HttpGet]
        public IActionResult StudentData(int count = 10)
        {
            ViewData["Count"] = count;
            if (!_memoryCache.TryGetValue("studentdata", out List<Student> student)) {

                student = _db.Students
                .Include(s => s.Course)
                .Include(s => s.guardian)
                .Take(count)
                .ToList();

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                    SlidingExpiration = TimeSpan.FromMinutes(5)
                };

                _memoryCache.Set("studentdata", student, cacheOptions);

            }
            ViewBag.Student = student;

            ViewBag.TotalStudents = _db.Students.Count();
            ViewBag.Course = _db.Courses.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> StudentData(Student student)
        {

            ViewBag.Student = _db.Students.Include(s => s.guardian).Include(s => s.Course).ToList();
            ViewBag.Course = _db.Courses.Include(c=>c.Semesters).ToList();


            if (ModelState.IsValid)
            {
                _memoryCache.Remove("studentdata");
               var result = await _studentService.AddStudent(student);
                if(!result.Success)
                {
                    ModelState.AddModelError("Email", result.Message);
                    return View(student);
                }

                return RedirectToAction("StudentData");
            }

            return View(student);
        }
        [HttpPost]
        public IActionResult GetSemester(int courseId)
        {
            var sem =_viewService.GetSemestersByCourseIdAsync(courseId);
            return Json(sem);
        }
        [HttpGet]
        public async Task<IActionResult> UpgradeSemester()
        {
            ViewBag.Course= await _viewService.GetCoursesAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpgradeSemester(int batch , int courseId)
        {
            ViewBag.Course = await _viewService.GetCoursesAsync();
            var students = await _db.Students
    .Include(s => s.Course)
        .ThenInclude(c => c.Semesters)
    .Where(s => s.CourseId == courseId && s.Batchs == batch)
    .ToListAsync();
            foreach (var student in students)
            {
                bool nextSemesterExists = student.Course.Semesters
        .Any(sem => sem.Id == student.SemesterId + 1);

                if (nextSemesterExists)
                {
                    student.SemesterId++;
                }
                else {

                    return Ok(new
                    {
                        success = false,
                        message = "Semester upgraded to maximum"
                    });
                }
                
            }
            await _db.SaveChangesAsync();
            return Ok(new
            {
                success = true,
                message = "Semester upgraded successfully"
            });
        }
        [HttpPost]
        public IActionResult GetBatchStudentByCourse(int courseId)
        {
            string cacheKey = $"batches_{courseId}";

            // Try to get data from cache
            if (!_memoryCache.TryGetValue(cacheKey, out List<int> batches))
            {
                // Cache miss → fetch from database
                batches = _db.Students
                    .Where(s => s.CourseId == courseId)
                    .Select(s => s.Batchs)
                    .Distinct()
                    .ToList();

                // Store in cache with expiration
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                    SlidingExpiration = TimeSpan.FromMinutes(5)
                };

                _memoryCache.Set(cacheKey, batches, cacheOptions);
            }

            // Return JSON response
            return Json(batches);
        }
        [HttpGet]
        public IActionResult EditStudentData(int id)
        {

            var student = _db.Students.Include(s => s.guardian).Include(s => s.Semester).FirstOrDefault(s => s.Id == id);

            student.Batchs =DateTime.Now.Year;

            _memoryCache.Remove("studentdata");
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
        public async Task< IActionResult> DeleteStudentData(int id) {


            var data=_db.Students.Find(id);
            if (data != null) {
             var user=  await _userManager.FindByIdAsync(data.userId);
                await _userManager.DeleteAsync(user);
                _memoryCache.Remove("studentdata");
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
        [HttpGet]
        public IActionResult AssignSubject()
        {

            ViewBag.Teachers = _db.Teachers.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();

            return View();
        }
        [HttpPost]
        public IActionResult AssignSubject(int teacherId, int subjectId)
        {

            ViewBag.Teachers = _db.Teachers.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();
            var teacher = _db.Teachers.Include(t => t.Subjects).FirstOrDefault(t => t.Id == teacherId);
            if (teacher != null) {
                teacher.Subjects.Add(_db.Subjects.Find(subjectId));
                _db.Update(teacher);
                _db.SaveChanges();
                return View();
            }
           

            return View();
        }


        public IActionResult ViewDetail()
        {
           var student = _viewService.GetStudentDetailsAsync().Result;
            
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> StudentBySemester(int semesterId)
        {
           var student= await _viewService.GetStudentDetailsBySemesterAsync(semesterId);
            if (student == null) { 
           
                return BadRequest(new { Success = false, Message = "No students found for the selected semester." });
               
            }
            return Ok(
                new
                { 
                Success=true,
                Student=student,
               
                message = "Students retrieved successfully for the selected semester."


                }
                
                );
        }
    }
}