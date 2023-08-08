using Application.Features.Common;

namespace Application.Features.Notifications.Dtos
{
    public class UpdateNotificationDto : BaseDto, INotificationDto
    {
        public string Content { get; set; }
        public string Title { get; set; }
    }
}
