using Microsoft.AspNetCore.Mvc;
using EcommerceApp.Models;
namespace EcommerceApp.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            //passes an ContactViewModel object to a view.
            return View(new ContactViewModel());
        }
    }
}
