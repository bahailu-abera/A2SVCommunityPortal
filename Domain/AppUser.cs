using Microsoft.AspNetCore.Identity;

namespace Domain;

public class AppUser : IdentityUser
{
    public UserProfile? UserProfile { get; set; }
    public Waitlist Waitlist { get; set; }
    public List<Notification> Notifications { get; set; }
}