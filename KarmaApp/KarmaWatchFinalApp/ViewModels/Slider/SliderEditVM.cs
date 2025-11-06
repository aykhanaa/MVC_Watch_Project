using System.ComponentModel.DataAnnotations;

namespace KarmaWatchFinalApp.ViewModels.Slider
{
    public class SliderEditVM
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public IFormFile Photo { get; set; }
        [Required]
        public string Image { get; set; }
    }
}
