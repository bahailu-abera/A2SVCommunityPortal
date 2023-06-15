using Application.Common;
using Application.Features.Waitlist.Dto;
using MediatR;

namespace Application.Features.Profile.CQRS.Commands
{
    public class ApplayCommand : IRequest<CommonResponse<WaitlistDto>>
    {
        public string UserId { get; set; }
    }
}