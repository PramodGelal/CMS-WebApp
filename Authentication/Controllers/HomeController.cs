using Authentication.Data;
using Authentication.Migrations;
using Authentication.Models;
using Authentication.Services.Account;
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
        private readonly IProfileImage _profileImage;

        private readonly UserManager<IdentityUser> _userManager;
        public HomeController(ApplicationDbContext db,IProfileImage profileImage,
            UserManager<IdentityUser> userManager
            )
        {
            _profileImage = profileImage;
            _userManager = userManager;
            _db = db;
        }
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated) {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;
                    
                    }
            else
            {
                ViewBag.ProfileImage = null;
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> ChangeProfile() {

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;

            }
            else
            {
                ViewBag.ProfileImage = null;
            }
            return View();
                
                }
        [HttpPost]
        public async Task<IActionResult> ChangeProfile(IFormFile ProfileImage,string username)
        {

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;

            }
            else
            {
                ViewBag.ProfileImage = null;
            }
            var student = await _db.Students.Where(s => s.Email == username).FirstOrDefaultAsync();


            if (ProfileImage != null)
            {

                string filename = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);


                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", filename);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ProfileImage.CopyToAsync(stream);
                }
                if (student.Profile != null)
                {
                    student.Profile.Url = "/images/" + filename;
                }
                else
                {
                    student.Profile = new Profile
                    {
                        Url = "/images/" + filename
                    };

                }
            }
            else
            {

                student.Profile.Url = "/images/favicon.ico" ;

            }
            await _db.SaveChangesAsync();

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;

            }
            else
            {
                ViewBag.ProfileImage = null;
            }

            return View();
        }

        public IActionResult Subject()
        {

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;

            }
            else
            {
                ViewBag.ProfileImage = null;
            }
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
            {
                var email = User.Identity.Name;
                ViewBag.ProfileImage = _profileImage.GetProfileUrlByEmail(email) ?? string.Empty;

            }
            else
            {
                ViewBag.ProfileImage = null;
            }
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
