using Application.Features.Common;

namespace Application.Features.Announcements.Dto
{
    public class AnnouncementDto : BaseDto, IAnnouncementDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
