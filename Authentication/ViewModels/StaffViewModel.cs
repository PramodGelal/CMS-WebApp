using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Authentication.Models;
using Microsoft.AspNetCore.Identity;

namespace Authentication.ViewModels
{
    public class StaffViewModel
    {
        // Bound item for the Add/Edit form
        public Staff Staff { get; set; } = new Staff();

        // List shown in the table
        public IEnumerable<Staff> StaffList { get; set; } = Enumerable.Empty<Staff>();

        // Convenience count
        public int StaffCount { get; set; }

        // Roles dropdown (from RoleManager)
        public IEnumerable<SelectListItem> StaffRoles { get; set; } = Enumerable.Empty<SelectListItem>();

        // Users dropdown (unassigned users for Add form)
        public IEnumerable<SelectListItem> Users { get; set; } = Enumerable.Empty<SelectListItem>();

        // Role → count (for pie chart)
        public Dictionary<string, int> UserCounts { get; set; } = new();

        // Year-Month → count (for line chart)
        public Dictionary<string, int> StaffJoiningByMonth { get; set; } = new();

        // Role → average salary (for bar chart)
        public Dictionary<string, decimal> SalaryByRole { get; set; } = new();
        // ViewModel
        public List<object> StaffListJson { get; set; } = new();
    }
}