using System.Diagnostics;
using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //ViewBag: Transfers Data From Controller To View
            //ViewBag -> Key:Value
            ViewBag.Message = "Welcome To Ecommerce App!";
            ViewBag.Date = DateTime.Now.ToString("dddd, MMMM dd yyyy");
            return View();
        }

        //Attribute Route: provide custom names
        [Route("about-us")]
        public IActionResult About()
        {
            ViewBag.Title = "About Us";
            ViewBag.Message = "This is No AI App.";
            return View();
        }
        public IActionResult Privacy()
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
