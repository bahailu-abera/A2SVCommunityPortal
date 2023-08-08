namespace Application.Features.Notifications.Dtos
{
    public class NotificationDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
