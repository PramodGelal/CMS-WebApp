using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Authentication.Models;


//Staff View Model
namespace Authentication.ViewModels
{
    // ViewModel used by Authentication/Views/Staff/StaffData.cshtml
    // Adds the missing StaffRoles property (for asp-items) and other members
    // referenced from the view: Staff, StaffList, StaffCount.
    public class StaffViewModel
    {
        // Bound item for the Add form
        public Staff Staff { get; set; } = new Staff();

        // List shown in the table
        public IEnumerable<Staff> StaffList { get; set; } = Enumerable.Empty<Staff>();

        // Convenience count used in the view
        public int StaffCount { get; set; }

        
        public IEnumerable<SelectListItem> StaffRoles { get; set; } = Enumerable.Empty<SelectListItem>();

        //For Pie chart
        public Dictionary<string, int> StaffRoleCounts { get; set; } = new();


        // For Line chart
        public Dictionary<string, int> StaffJoiningByMonth { get; set; } = new();

        // For Bar chart
        public Dictionary<string, decimal> SalaryByRole { get; set; } = new();
    }
}