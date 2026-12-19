using Fullstack_Design_Concept.Models;

namespace Fullstack_Design_Concept.Data
{
    public static class SampleData
    {

        public static bool IsLoggedIn = false;
        public static int CurrentUserId = 1;

        public static List<ProjectDemo> Projects = new()
    {
        new() { Id = 1, Title = "Cat adoption app", Description = "A web app that matches cats in shelters with new owners. Users create a profile with their home situation and preferences, and the app suggests cats that fit. Shelters can publish cats, update their status and chat with interested owners.", ImageUrl = "https://picsum.photos/seed/cats/600/400", Skills = new() { "C#", "SQL" } },
        new() { Id = 2, Title = "Budget tracker", Description = "A personal finance app for tracking monthly spending. Users log expenses in categories, set budgets and get warnings when they are close to the limit. Charts show where the money goes over time, and data can be exported to CSV.", ImageUrl = "https://picsum.photos/seed/Nature/600/400", Skills = new() { "ASP.NET", "EF Core" } },
        new() { Id = 3, Title = "Podcast hub", Description = "A place to collect, rate and discuss podcasts. Users follow their favourite shows, write short reviews and build playlists of episodes. The start page highlights trending podcasts based on ratings from the community.", ImageUrl = "https://picsum.photos/seed/Podcast/600/400", Skills = new() { "MongoDB", "C#" } },
        new() { Id = 4, Title = "Portfolio builder", Description = "A tool for creating a personal CV site in minutes. Users pick a template, fill in experience, skills and projects, and publish a page they can share with employers. The goal is a clean, responsive site without writing any code.", ImageUrl = "https://picsum.photos/seed/Trees/600/400", Skills = new() { "HTML", "CSS" } },
        new() { Id = 5, Title = "Study planner", Description = "An app that helps students plan courses, deadlines and study sessions. Users add their courses and exams, and the planner suggests a weekly schedule. Reminders and a progress view make it easy to see what is left before each deadline.", ImageUrl = "https://picsum.photos/seed/Study/600/400", Skills = new() { "JavaScript", "API" } },
        new() { Id = 6, Title = "Recipe finder", Description = "Find recipes based on the ingredients you already have at home. Users enter what is in the fridge, and the app suggests dishes ranked by how few extra items are needed. Favourite recipes can be saved and shared with friends.", ImageUrl = "https://picsum.photos/seed/Book/600/400", Skills = new() { "React", "SQL" } }
    };



        public static List<MessageDemo> Messages = new()
    {
        new() { Id = 1, SenderName = "Emma Lind",RecipientId = 2, SentAt = new DateTime(2026, 12, 17, 9, 12, 0), IsRead = false,
            Text = "Hi! I saw your Cat adoption app and would love to help with the frontend. Are you still looking for people?" },
        new() { Id = 2, SenderName = "Omar Haddad", RecipientId = 1, SentAt = new DateTime(2026, 12, 16, 18, 40, 0), IsRead = false,
            Text = "Your profile matches what we need for our Budget tracker. Do you have time for a quick chat this week?" },
        new() { Id = 3, SenderName = "Sara Nilsson", RecipientId = 1, SentAt = new DateTime(2026, 12, 15, 14, 5, 0), IsRead = true,
            Text = "Thanks for joining the Study planner project! Our first meeting is on Monday at 10." },
        new() { Id = 4, SenderName = "Jonas Berg", RecipientId = 2, SentAt = new DateTime(2026, 12, 12, 11, 30, 0), IsRead = true,
            Text = "Great work on the design so far. Could you share the logo files with the rest of the team?" }
    };
        

    public static List<SkillDemo> Skills = new()
      {
         new() { Id = 1, Name = "C#",         Category = SkillCategory.ProgrammingLanguage },
         new() { Id = 2, Name = "JavaScript", Category = SkillCategory.ProgrammingLanguage },
         new() { Id = 3, Name = "ASP.NET Core", Category = SkillCategory.Framework },
         new() { Id = 4, Name = "React",      Category = SkillCategory.Framework },
         new() { Id = 5, Name = "SQL Server", Category = SkillCategory.Database },
         new() { Id = 6, Name = "MongoDB",    Category = SkillCategory.Database },
         new() { Id = 7, Name = "Git",        Category = SkillCategory.Tool },
         new() { Id = 8, Name = "Figma",      Category = SkillCategory.Tool },
     };

        public static List<UserDemo> Users = new()
     {
         new() { Id = 1, Name = "Emma Lind", Title = "Frontend developer",
            Email = "emma.lind@example.com", Address = "Örebro, Sweden", AboutMe = "Frontend developer who loves turning designs into fast, accessible interfaces. I enjoy working closely with designers and I'm looking for projects where UX really matters.",
            ImageUrl = "https://i.pravatar.cc/150?img=5",
            Skills = new() { Skills[1], Skills[3], Skills[7] } },

    new() { Id = 2, Name = "Omar Haddad", Title = "Backend developer",
            Email = "omar.haddad@example.com", Address = "Stockholm, Sweden", AboutMe = "Backend developer focused on APIs and databases. I like clean architecture, good tests and solving tricky performance problems. Happy to mentor juniors.",
            ImageUrl = "https://i.pravatar.cc/150?img=12",
            Skills = new() { Skills[0], Skills[2], Skills[4] } },

    new() { Id = 3, Name = "Sara Nilsson", Title = "Fullstack student",
            Email = "sara.nilsson@example.com", Address = "Västerås, Sweden", AboutMe = "Fullstack student in my final year. I've built a few small web apps with ASP.NET Core and React and want to join a real team project to learn more.",
            ImageUrl = "https://i.pravatar.cc/150?img=9",
            Skills = new() { Skills[0], Skills[1], Skills[5], Skills[6] } },

    new() { Id = 4, Name = "Jonas Berg", Title = "UX designer",
            Email = "jonas.berg@example.com", Address = "Uppsala, Sweden", AboutMe = "UX designer who starts every project with the user. I do research, wireframes and prototypes in Figma, and I'm curious about how developers work.",
            ImageUrl = "https://i.pravatar.cc/150?img=15", IsPrivate = true,
            Skills = new() { Skills[7] } },

    new() { Id = 5, Name = "Lina Karlsson", Title = "Data engineer",
            Email = "lina.karlsson@example.com", Address = "Göteborg, Sweden", AboutMe = "Data engineer who builds pipelines and reports. I enjoy making messy data useful and I'm interested in projects with statistics or dashboards.",
            ImageUrl = "https://i.pravatar.cc/150?img=20",
            Skills = new() { Skills[0], Skills[4], Skills[5] } }, 

    new() { Id = 6, Name = "Ali Rahimi", Title = "Mobile developer",
            Email = "ali.rahimi@example.com", Address = "Malmö, Sweden", AboutMe = "Mobile developer building apps for iOS and Android. I care about smooth animations and offline support, and I'm keen to try more web development.",
            ImageUrl = "https://i.pravatar.cc/150?img=33",
            Skills = new() { Skills[1], Skills[3], Skills[6] } },

    new() { Id = 7, Name = "Maja Ek", Title = "UI/UX designer",
            Email = "maja.ek@example.com", Address = "Linköping, Sweden", AboutMe = "UI/UX designer with a love for clean layouts and strong colours. I create design systems and like to stay involved all the way to launch.",
            ImageUrl = "https://i.pravatar.cc/150?img=25", IsPrivate = true,
            Skills = new() { Skills[7], Skills[1] } },

    new() { Id = 8, Name = "Erik Johansson", Title = ".NET developer",
            Email = "erik.johansson@example.com", Address = "Karlstad, Sweden", AboutMe = ".NET developer with a few years of experience in C# and SQL Server. I like Entity Framework, well-structured code and helping teams ship on time.",
            ImageUrl = "https://i.pravatar.cc/150?img=52",
            Skills = new() { Skills[0], Skills[2], Skills[4], Skills[6] } },

    new() { Id = 9, Name = "Nora Svensson", Title = "Computer science student", 
            Email = "nora.svensson@example.com", Address = "Örebro, Sweden", AboutMe = "Computer science student interested in algorithms and backend development. Looking for a first project where I can contribute and learn from others.",
            ImageUrl = "https://i.pravatar.cc/150?img=44",
            Skills = new() { Skills[1], Skills[5] } },

     new() { Id = 10, Name = "Viktor Holm", Title = "DevOps engineer",
            Email = "viktor.holm@example.com", Address = "Umeå, Sweden", AboutMe = "DevOps engineer who automates everything. I set up CI/CD, Docker and cloud hosting, and I enjoy helping teams deploy with confidence.",
            ImageUrl = "https://i.pravatar.cc/150?img=59",
            Skills = new() { Skills[6], Skills[4], Skills[0] } },

    new() { Id = 11, Name = "Hanna Lund", Title = "Frontend student",
            Email = "hanna.lund@example.com", Address = "Jönköping, Sweden", AboutMe = "Frontend student who enjoys HTML, CSS and JavaScript. I'm building my portfolio and would love to work on a project with a real design.",
            ImageUrl = "https://i.pravatar.cc/150?img=47",
            Skills = new() { Skills[1], Skills[3], Skills[7] } },

    new() { Id = 12, Name = "Samir Ahmed", Title = "Fullstack developer",
            Email = "samir.ahmed@example.com", Address = "Örebro, Sweden", AboutMe = "Fullstack developer comfortable in both C# and JavaScript. I like taking a feature from idea to database and I'm always up for a hackathon.",
            ImageUrl = "https://i.pravatar.cc/150?img=60",
            Skills = new() { Skills[0], Skills[1], Skills[2], Skills[3], Skills[4] } },

    new() { Id = 13, Name = "Elin Persson", Title = "Database administrator",
            Email = "elin.persson@example.com", Address = "Sundsvall, Sweden", AboutMe = "Database administrator who keeps data safe and fast. I design schemas, write efficient queries and enjoy reviewing data models.",

            ImageUrl = "https://i.pravatar.cc/150?img=32", IsPrivate = true,
            Skills = new() { Skills[4], Skills[5] } },

    new() { Id = 14, Name = "Oskar Nyberg", Title = "Game developer",
            Email = "oskar.nyberg@example.com", Address = "Luleå, Sweden", AboutMe = "Game developer working in Unity and C#. I like creative projects and want to see how my skills fit in web development.",
            ImageUrl = "https://i.pravatar.cc/150?img=68",
            Skills = new() { Skills[0], Skills[6] } },

     };

        public static List<ProjectMemberDemo> ProjectMembers = new()
{
    new() { ProjectId = 1, UserId = 1, IsOwner = false  },
    new() { ProjectId = 1, UserId = 3, IsOwner = false },
    new() { ProjectId = 2, UserId = 2, IsOwner = true  },
    new() { ProjectId = 2, UserId = 1, IsOwner = false },
    new() { ProjectId = 2, UserId = 8, IsOwner = false },
    new() { ProjectId = 3, UserId = 3, IsOwner = true  },
    new() { ProjectId = 3, UserId = 12, IsOwner = false },
    new() { ProjectId = 4, UserId = 5, IsOwner = true  },
    new() { ProjectId = 4, UserId = 2, IsOwner = false },
    new() { ProjectId = 5, UserId = 12, IsOwner = true },
    new() { ProjectId = 5, UserId = 6, IsOwner = false },
    new() { ProjectId = 4, UserId = 6, IsOwner = false },
    new() { ProjectId = 3, UserId = 6, IsOwner = false },
    new() { ProjectId = 2, UserId = 6, IsOwner = false },
    new() { ProjectId = 1, UserId = 6, IsOwner = true },
};
        public static List<ReviewDemo> Reviews = new()
{
    new() { UserId = 3,  Quote = "I found my first real team project here. Two weeks later we had a working app and I had something to show in interviews." },
    new() { UserId = 8,  Quote = "The skill matching is spot on. I posted a project looking for a designer and got three great suggestions the same day." },
    new() { UserId = 11, Quote = "As a student it's hard to get experience. Sixfold made it easy to join projects and learn from people with more experience." },
};




    }
    }
