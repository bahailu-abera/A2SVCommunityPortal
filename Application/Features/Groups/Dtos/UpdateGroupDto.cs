namespace Application.Features.Groups.Dtos
{
    public class UpdateGroupDto : IGroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
    }
}
