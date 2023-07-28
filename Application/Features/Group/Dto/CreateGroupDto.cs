namespace Application.Features.Group.Dto
{
    public class CreateGroupDto
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
    }
}
