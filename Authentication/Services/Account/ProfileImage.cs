using Authentication.Data;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services.Account
{
    public class ProfileImage : IProfileImage
    {
        private readonly ApplicationDbContext _db;
        public ProfileImage(ApplicationDbContext db)
        {
            _db= db;
        }
        public string GetProfileUrlByEmail(string email)
        {

            var student = _db.Students.Include(s=>s.Profile).Where(s=>s.Email==email).FirstOrDefault();
            string url = student.Profile.Url;
            return url;
        }
    }
}
