namespace Fullstack_Design_Concept.Models
{
    public class StatisticsDemo
    {

        public int UserCount { get; set; }
        public int PublicProfiles { get; set; }
        public int PrivateProfiles { get; set; }
        public int ProjectCount { get; set; }
        public int MessageCount { get; set; }
        public double AvgMembersPerProject { get; set; }

        // Namn på skill + hur många användare som har den
        public List<(string Name, int Count)> TopSkills { get; set; } = new();
    }
}
