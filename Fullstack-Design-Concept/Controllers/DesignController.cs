using Fullstack_Design_Concept.Models;
using Microsoft.AspNetCore.Mvc;
using Fullstack_Design_Concept.Data;

namespace Fullstack_Design_Concept.Controllers
{
    public class DesignController : Controller
    {

        private bool IsOwner(int projectId) =>
    SampleData.IsLoggedIn && SampleData.ProjectMembers
        .Any(m => m.ProjectId == projectId
               && m.UserId == SampleData.CurrentUserId
               && m.IsOwner);



        public IActionResult Cv(int id = 1)
        {
            var user = SampleData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            if (user.IsPrivate && !SampleData.IsLoggedIn)
            {
                return View("PrivateProfile", user);
            }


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


        public IActionResult EditProject(int id)
        {
            if (!IsOwner(id)) return Forbid();

            var project = SampleData.Projects.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }




        public IActionResult About() => View();

        //public IActionResult ProjectDetails() => View();



        public IActionResult Projects(string? search, string? sort)
        {
            var projects = SampleData.Projects.AsEnumerable();

            // 1. Sök i titel, beskrivning och skills
            if (!string.IsNullOrWhiteSpace(search))
            {
                projects = projects.Where(p =>
                    p.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Skills.Any(s => s.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            // 2. Sortera
            projects = sort switch
            {
                "za" => projects.OrderByDescending(p => p.Title),
                "newest" => projects.OrderByDescending(p => p.Id),
                _ => projects.OrderBy(p => p.Title)   // standard: A–Z
            };

            // 3. Skicka tillbaka valen så att formuläret minns dem
            ViewData["Search"] = search;
            ViewData["Sort"] = sort ?? "az";

            return View(projects.ToList());
        }



        public IActionResult ProjectDetails(int id)
        {
            var project = SampleData.Projects.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();
            var memberships = SampleData.ProjectMembers.Where(pm => pm.ProjectId == id).ToList();

            ViewBag.Members = memberships
                .Select(pm => new
                {
                    User = SampleData.Users.FirstOrDefault(u => u.Id == pm.UserId),
                    pm.IsOwner
                })
                .Where(m => m.User != null)
                .OrderByDescending(m => m.IsOwner)      // ägaren först
                .Select(m => (m.User!, m.IsOwner))
                .ToList();


            var memberIds = memberships.Select(pm => pm.UserId).ToList();

            ViewBag.Matches = SampleData.Users
                .Where(u => u.IsActive && !u.IsPrivate && !memberIds.Contains(u.Id)
            && u.Id != SampleData.CurrentUserId)
                .Select(u => (User: u,
                              Matched: u.Skills.Select(s => s.Name)
                                               .Intersect(project.Skills, StringComparer.OrdinalIgnoreCase)
                                               .ToList()))
                .Where(x => x.Matched.Any())
                .OrderByDescending(x => x.Matched.Count)
                .Take(4)
                .ToList();

            ViewBag.IsOwner = SampleData.IsLoggedIn && SampleData.ProjectMembers
            .Any(m => m.ProjectId == id && m.UserId == SampleData.CurrentUserId && m.IsOwner);

            ViewBag.IsMember = SampleData.IsLoggedIn && SampleData.ProjectMembers
            .Any(m => m.ProjectId == id && m.UserId == SampleData.CurrentUserId);

            return View(project);
        }

        [HttpPost]
        public IActionResult JoinProject(int id)
        {
            if (!SampleData.IsLoggedIn)
                return RedirectToAction("Login");

            bool alreadyMember = SampleData.ProjectMembers
                .Any(m => m.ProjectId == id && m.UserId == SampleData.CurrentUserId);

            if (!alreadyMember)
            {
                SampleData.ProjectMembers.Add(new ProjectMemberDemo
                {
                    ProjectId = id,
                    UserId = SampleData.CurrentUserId,
                    IsOwner = false
                });
            }

            return RedirectToAction("ProjectDetails", new { id });
        }

        [HttpPost]
        public IActionResult LeaveProject(int id)
        {
            var membership = SampleData.ProjectMembers
                .FirstOrDefault(m => m.ProjectId == id && m.UserId == SampleData.CurrentUserId);

            // Ägaren får inte lämna sitt eget projekt (då blir projektet ägarlöst)
            if (membership != null && !membership.IsOwner)
                SampleData.ProjectMembers.Remove(membership);

            return RedirectToAction("ProjectDetails", new { id });
        }

        public IActionResult Users(string? q, int[]? skillIds)
        {
            var users = SampleData.Users
    .Where(u => u.IsActive)
    .Where(u => !SampleData.IsLoggedIn || u.Id != SampleData.CurrentUserId);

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
        public IActionResult EditProfile()
        {

            if (!SampleData.IsLoggedIn) return RedirectToAction("Login");

            var user = SampleData.Users.FirstOrDefault(u => u.Id == SampleData.CurrentUserId);

            if (user == null) return NotFound();

            var model = new EditProfileDemo
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                Address = user.Address,
                AboutMe = user.AboutMe,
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

            if (!SampleData.IsLoggedIn || model.Id != SampleData.CurrentUserId)
                return StatusCode(403);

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
            user.AboutMe = model.AboutMe;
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

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDemo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginDemo model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Demo: kolla bara att e-posten finns bland exempelanvändarna.
            // I det riktiga projektet: SignInManager.PasswordSignInAsync(...)
            var user = SampleData.Users.FirstOrDefault(u =>
                u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                // Fel som inte hör till ett visst fält -> visas i validation-summary
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            SampleData.IsLoggedIn = true;
            SampleData.CurrentUserId = user.Id;
            return RedirectToAction("Cv", new { id = user.Id });
        }

        public IActionResult AccountSettings(int id = 1)
        {
            var user = SampleData.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }
        public IActionResult Logout()
        {
            SampleData.IsLoggedIn = false;
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (!SampleData.IsLoggedIn) return RedirectToAction("Login");
            return View(new ChangePasswordDemo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordDemo model)
        {
            if (!SampleData.IsLoggedIn) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(model);

            // Riktiga projektet: await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            TempData["Success"] = "Your password has been changed.";
            return RedirectToAction("AccountSettings", new { id = SampleData.CurrentUserId });
        }

        public IActionResult Messages(int? id)
        {
            if (!SampleData.IsLoggedIn)
                return RedirectToAction("Login");

            var mine = SampleData.Messages
                .Where(m => m.RecipientId == SampleData.CurrentUserId)
                .OrderByDescending(m => m.SentAt)
                .ToList();

            var selected = mine.FirstOrDefault(m => m.Id == id) ?? mine.FirstOrDefault();
            if (selected != null) selected.IsRead = true;

            ViewData["SelectedId"] = selected?.Id;
            return View(mine);



        }


    }


}
