using System.ComponentModel.DataAnnotations;

namespace KarmaWatchFinalApp.ViewModels.Team
{
    public class TeamCreateVM
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Position { get; set; }
        public IFormFile Photo { get; set; }
    }
}
