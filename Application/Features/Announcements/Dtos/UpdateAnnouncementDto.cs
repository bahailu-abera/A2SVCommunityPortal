using Application.Features.Common;

namespace Application.Features.Announcements.Dtos
{
    public class UpdateAnnouncementDto : BaseDto, IAnnouncementDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
