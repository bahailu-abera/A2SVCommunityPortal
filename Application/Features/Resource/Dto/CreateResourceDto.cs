namespace Application.Features.Resources.Dto
{
    public class CreateResourceDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public long TopicId { get; set; }
    }
}
