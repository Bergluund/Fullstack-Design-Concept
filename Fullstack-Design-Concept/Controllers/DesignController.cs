using Fullstack_Design_Concept.Models;
using Microsoft.AspNetCore.Mvc;
using Fullstack_Design_Concept.Data;

namespace Fullstack_Design_Concept.Controllers
{
    public class DesignController : Controller
    {

        public IActionResult Cv(int id = 1)
        {
            var user = SampleData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            // Alla kopplingar för just den här användaren
            var memberships = SampleData.ProjectMembers.Where(m => m.UserId == id).ToList();

            // Hämta projekten som kopplingarna pekar på
            var projects = SampleData.Projects
                .Where(p => memberships.Any(m => m.ProjectId == p.Id))
                .ToList();

            ViewBag.User = user;
            ViewBag.OwnedIds = memberships.Where(m => m.IsOwner).Select(m => m.ProjectId).ToList();
            return View(projects);
        }



        public IActionResult CreateProject() => View(new ProjectDemo());
        public IActionResult EditProject(int id) =>
            View(SampleData.Projects.FirstOrDefault(p => p.Id == id));

        public IActionResult Login() => View();
        public IActionResult Messages(int? id)
        {
            ViewData["SelectedId"] = id;
            return View(SampleData.Messages);
        }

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

        public IActionResult Users(string? q, int[]? skillIds)
        {
            var users = SampleData.Users.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(q))
                users = users.Where(u => u.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                                      || u.Title.Contains(q, StringComparison.OrdinalIgnoreCase));

            if (skillIds != null && skillIds.Length > 0)
                users = users.Where(u => u.Skills.Any(s => skillIds.Contains(s.Id)));

            ViewBag.Skills = SampleData.Skills;
            ViewBag.Query = q;
            ViewBag.SelectedSkills = skillIds ?? Array.Empty<int>();
            return View(users.ToList());
        }




    }



}
