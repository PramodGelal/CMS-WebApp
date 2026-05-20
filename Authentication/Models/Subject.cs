using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public int SemesterId { get; set; }
        public Semester Semester { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public List<Enrollment> Enrollments { get; set; }=new List<Enrollment>();
    }
}
