using Fullstack_Design_Concept.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fullstack_Design_Concept.Controllers
{
    public class DesignController : Controller
    {
   
        public IActionResult Cv() => View();

     
        public IActionResult Login() => View();
        public IActionResult Messages() => View();
        public IActionResult About() => View();

        public IActionResult ProjectDetails() => View();



        // Exempeldata
        public IActionResult Projects() => View(SampleData.Projects);
        public IActionResult ProjectDetails(int id) => View(SampleData.Projects.First(p => p.Id == id));
    }


}
