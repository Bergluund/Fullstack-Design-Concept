using System.ComponentModel.DataAnnotations;

namespace Fullstack_Design_Concept.Models
{
    public class EditProfileDemo
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [StringLength(60)]
        public string Title { get; set; } = "";

        [StringLength(100)]
        public string Address { get; set; } = "";

        [StringLength(1000)]
        [Display(Name = "About me")]
         public string AboutMe { get; set; } = "";

        [Url(ErrorMessage = "Enter a valid URL")]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = "";

        [Display(Name = "Private profile (only visible to logged-in users)")]
        public bool IsPrivate { get; set; }

        // Ikryssade skills (namnet matchar kryssrutornas name="SelectedSkillIds")
        public List<int> SelectedSkillIds { get; set; } = new();

        // "Add new skill"-fältet
        [StringLength(30)]
        [Display(Name = "Add new skill")]
        public string? NewSkillName { get; set; }





    }
}
