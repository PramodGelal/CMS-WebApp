using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Semester
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public List<Subject> Subjects { get; set; } = new List<Subject>();
        public List<Result> Results { get; set; } = new List<Result>();
        public List<Student> Students { get; set; } = new List<Student>();
        public List<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}
