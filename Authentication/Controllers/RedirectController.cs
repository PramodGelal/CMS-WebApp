using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    public class RedirectController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Index", "Admin");

                if (User.IsInRole("User"))
                    return RedirectToAction("Index", "Home");

                if (User.IsInRole("Staff"))
                    return RedirectToAction("Index", "Teacher");
            }

            return RedirectToAction("Login", "Account");
        }
    }
}
