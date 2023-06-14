using Application.Common;
using Application.Features.Profile.DTOs;
using MediatR;

namespace Application.Features.Profile.CQRS.Query;

public class GetUserProfileCommand : IRequest<CommonResponse<UserProfileDto>>
{
    public string UserId { get; set; }
}