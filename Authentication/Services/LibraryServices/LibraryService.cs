

using Authentication.Services.LibraryServices;
using Authentication.Data;
using Authentication.Models;

namespace Authentication.Services
{
    public class LibraryService : ILibraryServices
    {

        //DI
        private readonly ApplicationDbContext _context;

        public LibraryService(ApplicationDbContext context)
        {
            _context = context;
        }


    }
}