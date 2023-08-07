#nullable enable
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public UserProfile? UserProfile { get; set; }

#nullable disable warnings
        public Waitlist Waitlist { get; set; }

        public List<Notification> Notifications { get; set; }
#nullable restore warnings
    }
}
