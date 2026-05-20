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
        public int GuardianId { get; set; }
        public Guardian guardian { get; set; }
        public int CourseId { get; set; }
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        public Course Course { get; set; }

        public List<Enrollment> Enrollments { get; set; }=new List<Enrollment>();
        public List<Attendance> Attendances { get; set; }= new List<Attendance>();
        public List<Result> Results { get; set; } = new List<Result>();

    }
}
