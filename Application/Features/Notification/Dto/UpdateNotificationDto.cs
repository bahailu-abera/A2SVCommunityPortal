using Application.Features.Common;

namespace Application.Features.Notifications.Dto
{
    public class UpdateNotificationDto : BaseDto, INotificationDto
    {
        public string Content { get; set; }
        public DateTime NotifyTime { get; set; }
    }
}
