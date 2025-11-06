using Microsoft.AspNetCore.Identity;

namespace KarmaWatchFinalApp.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
