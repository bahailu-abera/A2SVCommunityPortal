namespace Application.Features.Resources.Dto
{
    public class ResourceTopicsDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public IEnumerable<ResourceListDto> Resources { get; set; }
    }
}
