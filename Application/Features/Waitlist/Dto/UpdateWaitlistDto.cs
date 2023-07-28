using Application.Features.Common;

using Domain.Common;

namespace Application.Features.Waitlists.Dto
{
    public class UpdateWaitlistDto : BaseDto, IWaitlistDto
    {
        public WaitlistStatus Status { get; set; }
    }
}
