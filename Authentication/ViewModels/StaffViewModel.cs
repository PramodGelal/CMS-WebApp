using System.Collections.Generic;
using Authentication.Models;


//Staff View Model
namespace Authentication.ViewModels
{
    public class StaffViewModel
    {
        // The form data (Staff being created/edited)
        public Staff Staff { get; set; } = new Staff();

        // List of all staff members to display in the view
        public List<Staff> StaffList { get; set; } = new List<Staff>();   // to be used in the controller

        // For dropdown (Roles list)
        public List<StaffRole> Roles { get; set; } = new List<StaffRole>();

        //For count 
        public int StaffCount { get; set; }
    }
}