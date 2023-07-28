using Domain.Common;

namespace Domain
{
    public class Waitlist : BaseEntity
    {
        public WaitlistStatus Status { get; set; } = WaitlistStatus.Pending;
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
