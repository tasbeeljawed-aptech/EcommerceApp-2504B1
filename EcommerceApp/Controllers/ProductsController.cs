using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class ProductsController : Controller
    {
        private Product[] _products =
          {
            new Product{Id=1, Name="Laptop", Price=75000, Stock=10, Description="15.6 Full HD"},
            new Product{Id=2, Name="Wireless Mouse", Price = 3200, Stock= 20, Description="USB Receiver" },
            new Product{Id=3, Name = "USB-C Hub", Price = 4000, Stock=5, Description = "7 In 1 Hub" }
        };
        public IActionResult Index()
        {
            return View(_products);
        }

        public IActionResult Details(int id)
        {
            //by given id -> product find Array
            var product = _products.FirstOrDefault(product => product.Id == id);
            //if we pass 999 id to url 
           if(product == null)
            {
                // it returns not found 404 error
                return NotFound();
            }
            return View(product);
        }
    }
}
