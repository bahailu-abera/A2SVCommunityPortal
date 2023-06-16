using Domain.Common;

namespace Domain
{
    public class Waitlist : BaseEntity
    {
        public WaitlistStatus Status { get; set; }
        public string UserId { get; set; }
        public AppUser AppUser { get; set; }

    }
}