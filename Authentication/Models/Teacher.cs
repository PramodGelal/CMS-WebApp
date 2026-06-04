using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        [EmailAddress]
        public required string Email { get; set; }

        public List<Subject> Subjects { get; set; }=new List<Subject>();

        public List<Semester> Semesters { get; set; }=new List<Semester>();
    }
}
