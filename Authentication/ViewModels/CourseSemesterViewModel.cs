using Authentication.Models;

namespace Authentication.ViewModels
{
    public class CourseSemesterViewModel
    {
        public string CourseName { get; set; }
        public List<string> SemesterNames { get; set; }
    }
}
