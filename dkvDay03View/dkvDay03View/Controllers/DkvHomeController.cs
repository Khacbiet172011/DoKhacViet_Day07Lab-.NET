using Microsoft.AspNetCore.Mvc;
using dkvDay03View.Models;
using System.Diagnostics;

namespace dkvDay03View.Controllers
{
    public class dkvHomeController : Controller
    {
        private readonly ILogger<dkvHomeController> _logger;

        public dkvHomeController(ILogger<dkvHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult dkvAbout()

        {
            return View();
        }
        public IActionResult dkvViewIf()

        {
            return View();
        }
        public IActionResult dkvViewLoop()

        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
