
using Authentication.Services;
using Authentication.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    public class StaffController : Controller
    {
        //Injecting Staff Service to use its methods in the controller
        private readonly IStaffService _staffService;

        //Constructor recieves the Service 
        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }


        // Added Action to use the methods inside the services 
        // and stores it in StaffViewModel 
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
                        )


            };//create the method to add the staff to the database and return the view with the data
            return View(vm);
        }


        //CREATE Staff 

        public async Task<IActionResult> CreateStaff(StaffViewModel vm)
        {
            if (ModelState.IsValid)
            {
                await _staffService.CreateStaffAsync(vm.Staff);
                return RedirectToAction("StaffData");
            }
            vm.StaffRoles = await _staffService.GetStaffRolesAsync();
            return View(vm);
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
            // preserve the posted active flag if needed
            var active = vm.Staff.IsActive;
            if (ModelState.IsValid)
            {
                await _staffService.UpdateStaffAsync(vm.Staff.Id, vm.Staff);
                return RedirectToAction("StaffData");
            }
            // Repopulate data needed by the view and return the view so validation
            // messages are shown to the user.
            vm.StaffRoles = await _staffService.GetStaffRolesAsync();
            return RedirectToAction("StaffData");
        }




        //DELETE Staff
        public async Task<IActionResult> DeleteOneStaff(int id)
        {
            var deletedStaff = await _staffService.DeleteStaff(id);
            if (deletedStaff == null)
            {
                return NotFound();
            }
            return RedirectToAction("StaffData");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
