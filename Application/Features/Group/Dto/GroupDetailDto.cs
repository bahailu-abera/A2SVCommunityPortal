using Application.Features.Profiles.Dto;

namespace Application.Features.Groups.Dto
{
    public class GroupDetailDto : GroupDto
    {
        public List<UserProfileDto> Members { get; set; }
    }
}
