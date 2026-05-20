using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Result
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }
        [Required(ErrorMessage = "StudentId is required")]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public  required double Marks { get; set; }
        public string? Grade { get; set; }
    }
}