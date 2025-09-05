using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;
namespace WebApplication3.Controllers
{
    public class ItemsController : Controller
    {
        public IActionResult Overview()
        {
            var items = new Items() { Id = 1, Name = "Item 1" };    
           
            return View(items);
        }
    } 
}
