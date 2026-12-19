using Fullstack_Design_Concept.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Fullstack_Design_Concept.Data;

namespace Fullstack_Design_Concept.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(SampleData.Projects);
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
