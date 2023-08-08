namespace Application.Features.Notifications.Dtos
{
    public class CreateNotificationDto : INotificationDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string UserId { get; set; }
    }
}
