using System.ComponentModel.DataAnnotations;

namespace KarmaWatchFinalApp.ViewModels.Essence
{
    public class EssenceCreateVM
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        
      
        [Required]
        public IFormFile Photo { get; set; }
    }
}
