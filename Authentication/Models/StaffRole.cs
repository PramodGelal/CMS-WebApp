using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


//Staff Roles
namespace Authentication.Models
{
    public class StaffRole
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;


        // 1 Role → many Staff
        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    }
}