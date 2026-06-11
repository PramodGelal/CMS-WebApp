using Authentication.Data;
using Authentication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Authentication.Controllers
{
    [Authorize(Roles = "User")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        private readonly UserManager<IdentityUser> _userManager;
        public HomeController(ApplicationDbContext db,
            UserManager<IdentityUser> userManager
            )
        {
            _userManager = userManager;
            _db = db;
        }
        public IActionResult Index()
        {



            return View();
        }

        public IActionResult Subject()
        {
            if (User.Identity.IsAuthenticated)
            {
                ViewBag.userName=User.Identity.Name;

                ViewBag.student = _db.Students.Where(s => s.Email == User.Identity.Name).Include(s => s.Subjects).ToList();

                return View();
            }


            return View();
        }
        [HttpGet]
        public async Task<IActionResult> DisplayResult()
        {
            if (User.Identity.IsAuthenticated)
            {var username= User.Identity.Name;
                var user1=await _userManager.FindByEmailAsync(username);
                ViewBag.userName = username;

                ViewBag.PublishedResult = _db.Results
    .Select(r => r.SemesterId)
    .Distinct()
    .ToList();
;


                ViewBag.Result = _db.Results.Include(r => r.Student).Where(r => r.Student.userId==user1.Id);
               ViewBag.student = _db.Students.Where(s => s.Email == User.Identity.Name).Include(s => s.Results).ThenInclude(r => r.Subject).FirstOrDefault();
                if (ViewBag.student != null)
                {
                    return View();
                }
            }
           return RedirectToAction("Index");
        }

    }
}
