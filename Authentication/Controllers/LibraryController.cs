using Microsoft.AspNetCore.Mvc;


namespace Authentication.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        // To load the library page from views 
        public IActionResult LibraryData()
        {
            return View();
        }
    }
}
