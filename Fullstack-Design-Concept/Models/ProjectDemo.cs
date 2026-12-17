namespace Fullstack_Design_Concept.Models
{


    //Exempeldata
    public class ProjectDemo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Skills { get; set; } = new();

        public string ImageUrl { get; set; } = "";
    }

    public static class SampleData
    {
        public static List<ProjectDemo> Projects = new()
    {
        new() { Id = 1, Title = "Cat adoption app", Description = "A web app that matches cats in shelters with new owners. Users create a profile with their home situation and preferences, and the app suggests cats that fit. Shelters can publish cats, update their status and chat with interested owners.", ImageUrl = "https://picsum.photos/seed/cats/600/400", Skills = new() { "C#", "SQL" } },
        new() { Id = 2, Title = "Budget tracker", Description = "Track monthly spending.", ImageUrl = "https://picsum.photos/seed/Nature/600/400", Skills = new() { "ASP.NET", "EF Core" } },
        new() { Id = 3, Title = "Podcast hub", Description = "Collect and rate podcasts.", ImageUrl = "https://picsum.photos/seed/Podcast/600/400", Skills = new() { "MongoDB", "C#" } },
        new() { Id = 4, Title = "Portfolio builder", Description = "Create a CV site in minutes.", ImageUrl = "https://picsum.photos/seed/Trees/600/400", Skills = new() { "HTML", "CSS" } },
        new() { Id = 5, Title = "Study planner", Description = "Plan courses and deadlines.", ImageUrl = "https://picsum.photos/seed/Study/600/400", Skills = new() { "JavaScript", "API" } },
        new() { Id = 6, Title = "Recipe finder", Description = "Find recipes by ingredients.", ImageUrl = "https://picsum.photos/seed/Book/600/400", Skills = new() { "React", "SQL" } }
    };
    }



}
