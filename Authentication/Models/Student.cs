using Microsoft.Build.Framework.Profiler;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(\+977)?[9]\d{9}$",
         ErrorMessage = "Invalid phone number format")]
        public string Phone { get; set; }
        public string  Address { get; set; }
        public DateOnly Dob{ get; set; }
        public int GuardianId { get; set; }
        public Guardian guardian { get; set; }
        public string ?userId { get; set; }

        public int Batchs { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }
        public int? ProfileId { get; set; }
        public Profile? Profile { get; set; }
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        public List<Subject>? Subjects { get; set; }=new List<Subject>();
        public List<Attendance>? Attendances { get; set; }= new List<Attendance>();
        public List<Result>? Results { get; set; } = new List<Result>();

    }
}
