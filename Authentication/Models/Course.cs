using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }  

        public List<Semester> Semesters { get; set; } = new List<Semester>();
        public List<Student> Students { get; set; }= new List<Student>();
    }
}