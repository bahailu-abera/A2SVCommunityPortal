using Domain;

namespace Application.Features.Notifications.Dto
{
    public class CreateNotificationDto : INotificationDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string UserId { get; set; } 
    }
}
