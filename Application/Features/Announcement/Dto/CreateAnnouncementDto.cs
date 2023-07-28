namespace Application.Features.Announcements.Dto
{
    public class CreateAnnouncementDto : IAnnouncementDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
