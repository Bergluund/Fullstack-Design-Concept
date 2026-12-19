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

   



}
