namespace Application.Features.Group.Dto
{
    public interface IGroupDto
    {
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}
