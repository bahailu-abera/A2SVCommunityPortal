namespace Application.Features.Notifications.Dto
{
    public interface INotificationDto
    {
        public string Content { get; set; }
        public DateTime NotifyTime { get; set; }
    }
}
