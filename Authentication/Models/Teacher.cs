namespace Authentication.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }

        public List<Subject> Subjects { get; set; }
    }
}
