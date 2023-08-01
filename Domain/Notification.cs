using Domain.Common;

namespace Domain
{
    public enum NotificationType
    {
        APPLICATIONSTATUS,

        ANNOUNCEMENT,

        CONTESTCREATED,

        GROUPASSIGNED
    }

    public class Notification : BaseEntity
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public NotificationType Type { get; set; } = NotificationType.APPLICATIONSTATUS;
        public bool IsRead { get; set; } = false;
        public AppUser User { get; set; }
        public string UserId { get; set; }
    }

    public class GroupMembershipNotification : Notification
    {
        public GroupMembershipNotification(Group group)
        {
            Title = "New Group Membership";
            Content =
                $"Congratulations! You have joined the A2SV community. We are excited to have you on board. You have been assigned to the group '{group.Name}'. Join the group on Telegram using this link: '{group.TelegramLink}'. We look forward to your active participation and meaningful interactions within the community. Welcome aboard!";
            Type = NotificationType.GROUPASSIGNED;
        }
    }

    public class ContestCreatedNotification : Notification
    {
        public ContestCreatedNotification(Contest contest)
        {
            Title = "Contest Created";
            Content = $"{contest.Description}\nContest Date: {contest.Date}";
            Type = NotificationType.CONTESTCREATED;
        }
    }

    public class ApplicationAcceptanceNotification : Notification
    {
        public ApplicationAcceptanceNotification()
        {
            Title = "Application Acceptance";
            Content = "You have been added to waitlist and you will be joining a group soon.";
            Type = NotificationType.APPLICATIONSTATUS;
        }
    }

    public class AnnouncementNotification : Notification
    {
        public AnnouncementNotification(Announcement announcement)
        {
            Title = announcement.Title;
            Content = announcement.Description;
            Type = NotificationType.ANNOUNCEMENT;
        }
    }
}
