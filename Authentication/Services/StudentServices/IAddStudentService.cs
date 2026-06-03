using Authentication.Models;
namespace Authentication.Services.StudentServices
{
    public interface IAddStudentService
    {
        public  Task<ServiceResult> AddStudent(Student student);
    }
}
