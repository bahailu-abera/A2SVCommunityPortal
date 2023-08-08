namespace Application.Features.Groups.Dtos
{
    public class GroupDto : IGroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int MembersCount { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
    }
}
