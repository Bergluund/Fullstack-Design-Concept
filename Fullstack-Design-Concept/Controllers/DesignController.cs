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

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterDemo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterDemo model)
        {
            if (!ModelState.IsValid)
                return View(model);          // visa formuläret igen med felen

            TempData["Success"] = $"Welcome, {model.Name}! (demo, nothing saved)";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult EditProfile(int id = 1)
        {
            var user = SampleData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            var model = new EditProfileDemo
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                Address = user.Address,
                ImageUrl = user.ImageUrl,
                IsPrivate = user.IsPrivate,
                SelectedSkillIds = user.Skills.Select(s => s.Id).ToList()
            };

            ViewBag.Skills = SampleData.Skills;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(EditProfileDemo model)
        {
            var user = SampleData.Users.FirstOrDefault(u => u.Id == model.Id);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Skills = SampleData.Skills;
                return View(model);
            }

            // Find-or-create: finns skillen redan (oavsett stora/små bokstäver)? Annars skapa den.
            if (!string.IsNullOrWhiteSpace(model.NewSkillName))
            {
                var name = model.NewSkillName.Trim();
                var skill = SampleData.Skills.FirstOrDefault(s =>
                    s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (skill == null)
                {
                    skill = new SkillDemo
                    {
                        Id = SampleData.Skills.Max(s => s.Id) + 1,
                        Name = name,
                        Category = SkillCategory.Other
                    };
                    SampleData.Skills.Add(skill);
                }

                if (!model.SelectedSkillIds.Contains(skill.Id))
                    model.SelectedSkillIds.Add(skill.Id);
            }

            // Uppdatera användaren (i det riktiga projektet: EF Core + SaveChanges)
            user.Name = model.Name;
            user.Title = model.Title;
            user.Address = model.Address;
            user.ImageUrl = model.ImageUrl;
            user.IsPrivate = model.IsPrivate;
            user.Skills = SampleData.Skills.Where(s => model.SelectedSkillIds.Contains(s.Id)).ToList();

            return RedirectToAction("Cv", new { id = user.Id });
        }

        public IActionResult Statistics()
        {
            var model = new StatisticsDemo
            {
                UserCount = SampleData.Users.Count,
                PublicProfiles = SampleData.Users.Count(u => !u.IsPrivate),
                PrivateProfiles = SampleData.Users.Count(u => u.IsPrivate),
                ProjectCount = SampleData.Projects.Count,
                MessageCount = SampleData.Messages.Count,

                AvgMembersPerProject = SampleData.ProjectMembers
                    .GroupBy(pm => pm.ProjectId)
                    .Select(g => g.Count())
                    .DefaultIfEmpty(0)
                    .Average(),

                TopSkills = SampleData.Users
                    .SelectMany(u => u.Skills)          // alla skills från alla användare i en lista
                    .GroupBy(s => s.Name)               // gruppera per skill
                    .Select(g => (g.Key, g.Count()))    // namn + antal
                    .OrderByDescending(x => x.Item2)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }




    }





}
