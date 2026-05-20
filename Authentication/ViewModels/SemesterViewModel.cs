using Authentication.Models;

namespace Authentication.ViewModels
{
    public class SemesterViewModel
    {
        public Semester Semester { get; set; }
        public List<Course>? Courses { get; set; }
    }
}
