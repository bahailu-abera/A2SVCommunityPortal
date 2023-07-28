using Domain.Common;

namespace Application.Features.Waitlists.Dto
{
    public interface IWaitlistDto
    {
        public WaitlistStatus Status { get; set; }
    }
}
