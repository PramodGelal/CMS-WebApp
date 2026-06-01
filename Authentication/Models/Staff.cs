using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


//Staff
namespace Authentication.Models
{
    public class Staff
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }


        [Required]
        public DateTime DateOfJoining { get; set; }

        [Range(0, double.MaxValue)]   //prevents -ve salaries
        public decimal Salary { get; set; }

        public bool IsActive { get; set; } = true;


        // FK → StaffRole
        public int StaffRoleId { get; set; }

        [ForeignKey("StaffRoleId")]
        public StaffRole? StaffRole { get; set; }

    }
}