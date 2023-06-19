using Application.Features.Common;

namespace Application.Features.Waitlist.Dto
{
    public class WaitlistDto : BaseDto, IWaitlistDto
    {
        public string Status { get; set; }
        public string AppUserId { get; set; }


    }
}