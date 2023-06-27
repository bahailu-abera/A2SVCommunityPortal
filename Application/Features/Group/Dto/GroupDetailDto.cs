using Application.Features.Profile.DTOs;

namespace Application.Features.Group.Dto;

public class GroupDetailDto : GroupDto
{
    public List<UserProfileDto> Members { get; set; }
}