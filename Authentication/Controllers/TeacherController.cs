using Authentication.Data;
using Authentication.Models;
using Authentication.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace Authentication.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TeacherController(ApplicationDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {
            var student=_db.Students.Include(s=>s.guardian).Where(s => s.Id == id).FirstOrDefault();
            return new ViewAsPdf("TestPdf", student)
            {
                FileName = $"Student_{student.Name}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4
            };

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
        public IActionResult Results(ResultViewModel ResultViewModel)
        {
            var semester = _db.Semesters.Include(s => s.Subjects).Include(s => s.Students).Where(s => s.Id == ResultViewModel.Result.SemesterId).FirstOrDefault();
          
          
                var sem = semester.Students.Find(s=>s.Id == ResultViewModel.Result.StudentId)  ;
                if (!semester.Students.Any(s => s.Id == ResultViewModel.Result.StudentId))
                {
                    ModelState.AddModelError("", "Student is not enrolled in the selected semester.");
                    ViewBag.Courses = _db.Courses.Include(c => c.Semesters).ThenInclude(s => s.Subjects).Include(c => c.Students).ToList();
                    return View(ResultViewModel);
                }
                else
                {
                foreach (var subject in semester.Subjects)
                {
                    foreach (var subj in ResultViewModel.Subjects)
                    {
                        var su = subject.Id;
                            var p = subj.Id;
                        var name = subject.Name;
                        var nam1 = subj.Name;

                        if (subject.Id == subj.Id)
                        {
                            var result = new Result
                            {
                                StudentId = ResultViewModel.Result.StudentId,
                                SemesterId = ResultViewModel.Result.SemesterId,

                                ObtainMark = subj.ObtainMark,
                                SubjectId = subj.Id,

                            };
                            _db.Results.Add(result);
                            _db.SaveChanges();
                        }
                    }
                }
            }

           
            return RedirectToAction("Results");
        }
        [HttpPost]
        public IActionResult GetSemesterByCourse(int courseId)
        {
            var semesters = _db.Semesters.Where(s => s.CourseId == courseId).ToList();
            return Json(semesters);
        }
        [HttpPost]
        public IActionResult GetStudentsBySemester(int semesterId)
        {
            var students = _db.Students.Where(s => s.SemesterId == semesterId).ToList();
            return Json(students);
        }
        [HttpPost]
        public IActionResult GetSubjectsBySemester(int semesterId)
        {
            var subjects = _db.Subjects.Include(s=>s.Semester).Where(s => s.Semester.Id == semesterId).ToList();
            return Json(subjects);
        }
    }
}
  