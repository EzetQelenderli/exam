using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Areas.AdminPanel.Controllers
{
    public class DashBoardController : Controller
    {
        [Area("AdminPanel")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
