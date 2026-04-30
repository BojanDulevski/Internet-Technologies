using Microsoft.AspNetCore.Mvc;
using ConsoleApp1.Models; // Ova e klučno!

namespace ConsoleApp1.Controllers
{
    public class EventController : Controller
    {
        // Simulacija na baza
        private static List<Event> _events = new List<Event>
        {
            new Event { Id = 1, Name = "Skopje Marathon", Location = "Centar", Date = DateTime.Now.AddDays(10) },
            new Event { Id = 2, Name = "Fudbal: MKD vs ITA", Location = "Arena Todor Proeski", Date = DateTime.Now.AddDays(5) }
        };

        // Ova e akcijata koja kje ja povikame preku /Event
        public IActionResult Index()
        {
            return View(_events); // Prakjame lista do View-to
        }
    }
}