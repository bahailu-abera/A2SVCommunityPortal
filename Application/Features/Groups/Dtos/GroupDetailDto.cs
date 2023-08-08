using Application.Features.Profiles.Dtos;

namespace Application.Features.Groups.Dtos
{
    public class GroupDetailDto : GroupDto
    {
        public List<UserProfileDto> Members { get; set; }
    }
}
