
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


namespace Authentication.Controllers
{
    public class StaffController : Controller
    {
        //Injecting Staff Service to use its methods in the controller
        private readonly IEmailSender _emailSender;
        private readonly IAddStudentService _studentService;
        private readonly IUserService _userService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _db;
        private readonly IViewService _viewService;
        private readonly IStaffService _staffService;

        public StaffController(ApplicationDbContext db,
             IEmailSender emailSender,
             IViewService viewService,
             IAddStudentService studentService,
             IUserService userService,
             UserManager<IdentityUser> userManager,
             IStaffService staffService

            )
        {
            _viewService = viewService;
            _userService = userService;
            _emailSender = emailSender;
            _userManager = userManager;
            _db = db;
            _studentService = studentService;
            _staffService = staffService;
        }


        // To access staff data in various forms
        public async Task<IActionResult> StaffData()
        {
            //  List <--- Get Staff
            var staffList = await _staffService.GetAllStaffAsync();
            var vm = new StaffViewModel
            {
                StaffList = await _staffService.GetAllStaffAsync(),
                StaffCount = await _staffService.GetStaffCountAsync(),
                StaffRoles = await _staffService.GetStaffRolesAsync(),


                // LINQ on the list   (dictionary sort)
                StaffRoleCounts = staffList
                    .Where(s => s.StaffRole != null)
                    .GroupBy(s => s.StaffRole!.Name)
                    .ToDictionary(g => g.Key, g => g.Count()),
                // for counting no. of staff in each role

                // Groups staff by date (year/month)  - chronological order
                // Staff Joining  by month (dictionary sort)
                StaffJoiningByMonth = staffList
                    .GroupBy(s => new { s.DateOfJoining.Year, s.DateOfJoining.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .ToDictionary(
                        g => $"{g.Key.Year}-{g.Key.Month:D2}",
                        g => g.Count()
                        ),

                //For bar chart
                SalaryByRole = staffList
                    .Where(s => s.StaffRole != null)
                    .GroupBy(s => s.StaffRole!.Name)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Average(s => s.Salary)
                    )

            };//create the method to add the staff to the database and return the view with the data
            return View(vm);
        }


        //CREATE Staff 

        [HttpPost]
        public async Task<IActionResult> AddStaff(Staff staff)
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
                    return RedirectToAction("StaffData");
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
                        return RedirectToAction("StaffData");
                    }
                }
                _db.Staffs.Add(staff);
                _db.SaveChanges();
                return RedirectToAction("StaffData");


            }
            return RedirectToAction("StaffData");
        }


        // READ Staff
        public async Task<IActionResult> GetStaffDetails(int id)
        {
            var staff = await _staffService.GetByIdAsync(id);
            return Json(staff);
        }

        //UPDATE Staff

        public async Task<IActionResult> UpdateStaff(StaffViewModel vm)
        {
            if (ModelState.IsValid)
            {
                // Get existing staff BEFORE updating (to find their old email)
                var existingStaff = await _staffService.GetByIdAsync(vm.Staff.Id);

                // Update the Staff table
                await _staffService.UpdateStaffAsync(vm.Staff.Id, vm.Staff);

                // Sync Identity user if email changed
                if (existingStaff != null)
                {
                    var user = await _userManager.FindByEmailAsync(existingStaff.Email);
                    if (user != null)
                    {
                        user.Email = vm.Staff.Email;
                        user.UserName = vm.Staff.Email;
                        user.NormalizedEmail = vm.Staff.Email.ToUpper();
                        user.NormalizedUserName = vm.Staff.Email.ToUpper();
                        await _userManager.UpdateAsync(user);
                    }
                }

                return RedirectToAction("StaffData");
            }

            vm.StaffRoles = await _staffService.GetStaffRolesAsync();
            return RedirectToAction("StaffData");
        }




        //DELETE Staff
        public async Task<IActionResult> DeleteOneStaff(int id)
        {
            var staffToDelete = await _staffService.GetByIdAsync(id);
            if (staffToDelete == null)
                return NotFound();

            // Delete from Identity (Users table)
            var user = await _userManager.FindByEmailAsync(staffToDelete.Email);
            if (user != null)
                await _userManager.DeleteAsync(user);

            // Delete from Staff table
            await _staffService.DeleteStaff(id);

            return RedirectToAction("StaffData");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
