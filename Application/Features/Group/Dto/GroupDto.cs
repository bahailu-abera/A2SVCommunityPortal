using Application.Features.Profile.DTOs;

namespace Application.Features.Group.Dto
{
    public class GroupDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int MembersCount { get; set; }
        public string TelegramLink { get; set; }
        public long DivisionId { get; set; }
        public List<UserProfileDto> Members { get; set; }
    }
}