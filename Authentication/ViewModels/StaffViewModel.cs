using System.Collections.Generic;
using Authentication.Models;

namespace Authentication.ViewModels
{
    public class StaffViewModel
    {
        // The form data (Staff being created/edited)
        public Staff Staff { get; set; } = new Staff();

        // For dropdown (Roles list)
        public List<StaffRole> Roles { get; set; } = new List<StaffRole>();
    }
}