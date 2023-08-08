namespace Application.Features.Resources.Dtos
{
    public class ResourceTopicsDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public IEnumerable<ResourceListDto> Resources { get; set; }
    }
}
