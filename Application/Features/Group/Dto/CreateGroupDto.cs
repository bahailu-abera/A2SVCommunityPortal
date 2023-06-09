namespace Application.Features.Groups.Dto
{
    public class CreateGroupDto : IGroupDto
    {
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}
