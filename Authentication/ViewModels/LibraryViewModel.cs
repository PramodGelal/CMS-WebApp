using Microsoft.AspNetCore.Mvc;

namespace Authentication.ViewModels
{
    public class LibraryViewModel : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
