using Domain.Common;

namespace Application.Features.Waitlists.Dto
{
    public class CreateWaitlistDto : IWaitlistDto
    {
        public WaitlistStatus Status { get; set; }
        public string AppUserId { get; set; }
    }
}
