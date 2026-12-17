namespace Fullstack_Design_Concept.Models
{


    //Exempeldata
    public class ProjectDemo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Skills { get; set; } = new();
    }

    public static class SampleData
    {
        public static List<ProjectDemo> Projects = new()
    {
        new() { Id = 1, Title = "Cat adoption app", Description = "Match cats with new owners.", Skills = new() { "C#", "SQL" } },
        new() { Id = 2, Title = "Budget tracker", Description = "Track monthly spending.", Skills = new() { "ASP.NET", "EF Core" } },
        new() { Id = 3, Title = "Podcast hub", Description = "Collect and rate podcasts.", Skills = new() { "MongoDB", "C#" } },
        new() { Id = 4, Title = "Portfolio builder", Description = "Create a CV site in minutes.", Skills = new() { "HTML", "CSS" } },
        new() { Id = 5, Title = "Study planner", Description = "Plan courses and deadlines.", Skills = new() { "JavaScript", "API" } },
        new() { Id = 6, Title = "Recipe finder", Description = "Find recipes by ingredients.", Skills = new() { "React", "SQL" } }
    };
    }



}
