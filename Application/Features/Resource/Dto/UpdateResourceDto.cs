namespace Application.Features.Resources.Dto
{
    public class UpdateResourceDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public long TopicId { get; set; }
    }
}
