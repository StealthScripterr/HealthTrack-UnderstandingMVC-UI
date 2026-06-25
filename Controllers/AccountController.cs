using Microsoft.AspNetCore.Mvc;

namespace HealthTrack_UnderstandingMVC_UI.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
