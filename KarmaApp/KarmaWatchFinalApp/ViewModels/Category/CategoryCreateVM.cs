using System.ComponentModel.DataAnnotations;

namespace KarmaWatchFinalApp.ViewModels.Category
{
    public class CategoryCreateVM
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public IFormFile Photo { get; set; }
    }
}
