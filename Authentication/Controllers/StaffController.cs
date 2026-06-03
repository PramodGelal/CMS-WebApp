using AspNetCoreGeneratedDocument;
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
            var vm = new StaffViewModel
            {
                StaffList = await _staffService.GetAllStaffAsync(),
                StaffCount = await _staffService.GetStaffCountAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> GetStaffDetails(int id)
        {
            var staff = await _staffService.GetByIdAsync(id);
            return Json(staff);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
