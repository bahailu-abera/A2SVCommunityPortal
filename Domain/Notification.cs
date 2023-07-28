using Domain.Common;

namespace Domain
{
    public enum NotificationType
    {
        APPLICATION_STATUS,
        ANNOUNCEMENT
    }

    public class Notification : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public NotificationType Type { get; set; } = NotificationType.APPLICATION_STATUS;
        public bool IsRead { get; set; } = false;
        public AppUser User { get; set; }
        public string UserId { get; set; }
    }
}
