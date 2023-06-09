namespace Application.Features.Groups.Dto
{
    public interface IGroupDto
    {
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}
