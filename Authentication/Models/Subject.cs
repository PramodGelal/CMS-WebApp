using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        [Required]
        public string? SubjectCode { get; set; }
        [Required]
        public int Credit { get; set; }
        public int FullMark { get; set; }
        public int PassMark { get; set; }
        public int ObtainMark { get; set; }
        public int? SemesterId { get; set; }// different course ko sem ko name same vaya pani id diff xa 
        public Semester? Semester { get; set; }
        public List<Student>? Students { get; set; }
        public List<Teacher>? Teachers { get; set; }=new List<Teacher>();

        public List<Book>? Books { get; set; } = new List<Book>();
    }
}
