using Microsoft.AspNetCore.Mvc;

namespace WebApplication17.Controllers
{
    public class Repo1Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
