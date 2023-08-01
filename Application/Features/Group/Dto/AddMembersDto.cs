namespace Application.Features.Groups.Dto
{
    public class AddMembersDto : IAddToGroupDto
    {
        public long GroupId { get; set; }

        public List<string> Members { get; set; }
    }
}
