using Application.Features.Common;

namespace Application.Features.Group.Dto
{
    public class UpdateGroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
    }
}
