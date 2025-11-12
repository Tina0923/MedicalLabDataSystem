using Microsoft.AspNetCore.Mvc;

namespace _111316118.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Choose()
        {
            return View();
        }
    }
}
