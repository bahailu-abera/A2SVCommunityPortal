namespace Application.Features.Group.Dto
{
    public class AddMembersDto
    {
        public long GroupId { get; set; }
        public List<string> Members { get; set; }
    }
}
