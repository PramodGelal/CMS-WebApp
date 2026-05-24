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

        public List<Teacher> Teachers { get; set; }=new List<Teacher>();
    }
}
