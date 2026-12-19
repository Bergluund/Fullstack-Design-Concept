namespace Fullstack_Design_Concept.Models
{
    public enum SkillCategory { ProgrammingLanguage, Framework, Database, Tool, Other }

    public class SkillDemo
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public SkillCategory Category { get; set; }
    }

    public class UserDemo
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Title { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string AboutMe { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsPrivate { get; set; }

        public bool IsActive { get; set; } = true;
        public List<SkillDemo> Skills { get; set; } = new();
    }

 
     



}
