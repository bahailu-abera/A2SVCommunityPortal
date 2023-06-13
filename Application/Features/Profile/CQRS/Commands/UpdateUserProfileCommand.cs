using Application.Common;
using Application.Features.Profile.DTOs;
using MediatR;

namespace Application.Features.Profile.CQRS.Commands;

public class UpdateUserProfileCommand : IRequest<CommonResponse<UserProfileDto>>
{
    public string UserId { get; set; }
    public UpdateUserProfileDto UpdateUserProfileDto { get; set; }
}