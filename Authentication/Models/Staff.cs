using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

        public DateTime DateOfJoining { get; set; }

        public decimal Salary { get; set; }

        public bool IsActive { get; set; } = true;

     
        // FK → StaffRole
        public int StaffRoleId { get; set; }

        [ForeignKey("StaffRoleId")]
        public StaffRole? StaffRole { get; set; }

    }
}