using Application.Features.Profile.Dto;

namespace Application.Features.Groups.Dto
{
    public class GroupDetailDto : GroupDto
    {
        public List<UserProfileDto> Members { get; set; }
    }
}
