using Microsoft.AspNetCore.Mvc;

namespace SalesReportingApp.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Import()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}