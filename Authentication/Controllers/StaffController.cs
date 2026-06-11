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
             IStaffService staffService)
        {
            _viewService = viewService;
            _userService = userService;
            _emailSender = emailSender;
            _userManager = userManager;
            _db = db;
            _studentService = studentService;
            _staffService = staffService;
        }

        public async Task<IActionResult> StaffData()
        {
            var staffList = await _staffService.GetAllStaffAsync();

            var staffJson = new List<object>();
            var userRoles = new Dictionary<string, string>(); // UserId → RoleName

            foreach (var s in staffList)
            {
                var role = await _staffService.GetStaffRoleAsync(s);
                userRoles[s.UserId] = role ?? "No Role";

                staffJson.Add(new
                {
                    id = s.Id,
                    name = s.Name,
                    email = s.User?.Email,
                    phoneNumber = s.PhoneNumber,
                    address = s.Address,
                    dateOfJoining = s.DateOfJoining,
                    salary = s.Salary,
                    isActive = s.IsActive,
                    role = role ?? "—"
                });
            }

            var vm = new StaffViewModel
            {
                StaffList = staffList,
                StaffListJson = staffJson,
                StaffCount = await _staffService.GetStaffCountAsync(),
                Users = await _staffService.GetUsersAsync(),
                StaffRoles = await _staffService.GetStaffRolesAsync(),

                // Role distribution for pie chart
                UserCounts = userRoles
                    .GroupBy(r => r.Value)
                    .ToDictionary(g => g.Key, g => g.Count()),

                // Staff joining by month for line chart
                StaffJoiningByMonth = staffList
                    .GroupBy(s => new { s.DateOfJoining.Year, s.DateOfJoining.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .ToDictionary(
                        g => $"{g.Key.Year}-{g.Key.Month:D2}",
                        g => g.Count()
                    ),

                // Average salary by role for bar chart
                SalaryByRole = staffList
                    .Where(s => s.User != null && userRoles.ContainsKey(s.UserId))
                    .GroupBy(s => userRoles[s.UserId])
                    .ToDictionary(
                        g => g.Key,
                        g => g.Average(s => s.Salary)
                    )
            };

            return View(vm);
        }

        // CREATE : Add Staff
        [HttpPost]
        public async Task<IActionResult> AddStaff(Staff staff, string role, string email)
        {
            ModelState.Remove("staff.UserId");
            ModelState.Remove("staff.User");

            if (ModelState.IsValid)
            {
                // Check if user already exists
                var userExist = await _userManager.FindByEmailAsync(email);
                if (userExist != null)
                {
                    ViewData["FormFailed"] = "Email already exists";
                    return RedirectToAction("StaffData");
                }

                // Create Identity user
                var user = new IdentityUser { UserName = email, Email = email };
                var password = "Staff@" + new Random().Next(100, 1000);
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // Assign role
                    if (!string.IsNullOrEmpty(role))
                        await _userManager.AddToRoleAsync(user, role);

                    // Send credentials email
                    await _emailSender.SendEmailAsync(
                        email,
                        "App Login Details",
                        $"Hello {staff.Name}, your login details are — Username: {email} Password: {password}");

                    // Link staff to the new Identity user
                    staff.UserId = user.Id;
                    staff.User = null;
                    await _staffService.CreateStaffAsync(staff);
                }

                return RedirectToAction("StaffData");
            }

            return RedirectToAction("StaffData");
        }

        // READ Staff (for overlay/details)
        [HttpGet]
        public async Task<IActionResult> GetStaffDetails(int id)
        {
            var staff = await _staffService.GetByIdAsync(id);
            if (staff == null) return NotFound();

            var role = await _staffService.GetStaffRoleAsync(staff);

            return Json(new
            {
                staff.Id,
                staff.Name,
                email = staff.User?.Email,
                staff.PhoneNumber,
                staff.Address,
                staff.DateOfJoining,
                staff.Salary,
                staff.IsActive,
                role
            });
        }

        // UPDATE Staff
        [HttpPost]
        public async Task<IActionResult> UpdateStaff(StaffViewModel vm, string? newRole)
        {

            // preserve the posted active flag if needed
            var active = vm.Staff.IsActive;
            if (ModelState.IsValid)
            {
                await _staffService.UpdateStaffAsync(vm.Staff!.Id, vm.Staff, newRole);
                return RedirectToAction("StaffData");
            }

            vm.Users = await _staffService.GetUsersAsync();
            return RedirectToAction("StaffData");
        }

        // DELETE Staff
        [HttpPost]
        public async Task<IActionResult> DeleteOneStaff(int id)
        {
            var deleted = await _staffService.DeleteStaff(id);
            if (deleted == null)
                return NotFound();

            return RedirectToAction("StaffData");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}