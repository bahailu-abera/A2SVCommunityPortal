using Domain.Common;

namespace Application.Features.Waitlists.Dtos
{
    public interface IWaitlistDto
    {
        public WaitlistStatus Status { get; set; }
    }
}
