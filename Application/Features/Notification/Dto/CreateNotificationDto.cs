namespace Application.Features.Notifications.Dto
{
    public class CreateNotificationDto : INotificationDto
    {
        public string Content { get; set; }
        public DateTime NotifyTime { get; set; }
    }
}
