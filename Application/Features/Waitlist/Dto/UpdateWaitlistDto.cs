using Application.Features.Common;

namespace Application.Features.Waitlist.Dto
{
    public class UpdateWaitlistDto : BaseDto, IWaitlistDto
    {
        public string Status { get; set; }

    }
}