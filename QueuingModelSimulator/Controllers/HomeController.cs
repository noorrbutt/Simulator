using Microsoft.AspNetCore.Mvc;

namespace QueuingModelSimulator.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
