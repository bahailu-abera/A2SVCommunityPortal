namespace Application.Features.Groups.Dto
{
    public class GroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}
