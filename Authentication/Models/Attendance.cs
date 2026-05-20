using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}