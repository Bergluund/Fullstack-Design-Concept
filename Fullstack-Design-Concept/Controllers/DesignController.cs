using Fullstack_Design_Concept.Models;
using Microsoft.AspNetCore.Mvc;

namespace Fullstack_Design_Concept.Controllers
{
    public class DesignController : Controller
    {
   
        public IActionResult Cv() => View(SampleData.Projects.Take(5).ToList());

     
        public IActionResult Login() => View();
        public IActionResult Messages() => View();
        public IActionResult About() => View();

        //public IActionResult ProjectDetails() => View();



        // Exempeldata
        public IActionResult Projects() => View(SampleData.Projects);

        public IActionResult ProjectDetails(int id)
        {
            var project = SampleData.Projects.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }
    }


}
