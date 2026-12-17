namespace Fullstack_Design_Concept.Models
{


    //Exempeldata
    public class ProjectDemo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Skills { get; set; } = new();
        public string ImageUrl { get; set; } = "/images/default-avatar.png";

    }

    public static class SampleData
    {
        public static List<ProjectDemo> Projects = new()
    {
        new() { Id = 1, Title = "Cat adoption app", Description = "A web app that matches cats in shelters with new owners. Users create a profile with their home situation and preferences, and the app suggests cats that fit. Shelters can publish cats, update their status and chat with interested owners.", ImageUrl = "https://picsum.photos/seed/cats/600/400", Skills = new() { "C#", "SQL" } },
        new() { Id = 2, Title = "Budget tracker", Description = "A personal finance app for tracking monthly spending. Users log expenses in categories, set budgets and get warnings when they are close to the limit. Charts show where the money goes over time, and data can be exported to CSV.", ImageUrl = "https://picsum.photos/seed/Nature/600/400", Skills = new() { "ASP.NET", "EF Core" } },
        new() { Id = 3, Title = "Podcast hub", Description = "A place to collect, rate and discuss podcasts. Users follow their favourite shows, write short reviews and build playlists of episodes. The start page highlights trending podcasts based on ratings from the community.", ImageUrl = "https://picsum.photos/seed/Podcast/600/400", Skills = new() { "MongoDB", "C#" } },
        new() { Id = 4, Title = "Portfolio builder", Description = "A tool for creating a personal CV site in minutes. Users pick a template, fill in experience, skills and projects, and publish a page they can share with employers. The goal is a clean, responsive site without writing any code.", ImageUrl = "https://picsum.photos/seed/Trees/600/400", Skills = new() { "HTML", "CSS" } },
        new() { Id = 5, Title = "Study planner", Description = "An app that helps students plan courses, deadlines and study sessions. Users add their courses and exams, and the planner suggests a weekly schedule. Reminders and a progress view make it easy to see what is left before each deadline.", ImageUrl = "https://picsum.photos/seed/Study/600/400", Skills = new() { "JavaScript", "API" } },
        new() { Id = 6, Title = "Recipe finder", Description = "Find recipes based on the ingredients you already have at home. Users enter what is in the fridge, and the app suggests dishes ranked by how few extra items are needed. Favourite recipes can be saved and shared with friends.", ImageUrl = "https://picsum.photos/seed/Book/600/400", Skills = new() { "React", "SQL" } }
    };
    }



}
