namespace Application.Features.Announcements.Dtos
{
    public class CreateAnnouncementDto : IAnnouncementDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
