using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Result
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        public int ObtainMark { get; set; } 



        public string? Grade { get; set; }
    }
}