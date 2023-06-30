using Application.Features.Common;
using Domain.Common;

namespace Application.Features.Waitlist.Dto
{
    public class UpdateWaitlistDto : BaseDto, IWaitlistDto
    {
        public WaitlistStatus Status { get; set; }

    }
}