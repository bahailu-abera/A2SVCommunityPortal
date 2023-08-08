namespace Application.Features.Groups.Dtos
{
    public class CreateGroupDto : IGroupDto
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
    }
}
