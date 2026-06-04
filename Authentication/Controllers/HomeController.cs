using Authentication.Data;
using Authentication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Authentication.Controllers
{
    [Authorize(Roles = "User")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db)
        {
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
        public IActionResult DisplayResult()
        {
            if (User.Identity.IsAuthenticated)
            {
                ViewBag.userName = User.Identity.Name;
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
