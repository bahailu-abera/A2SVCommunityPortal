namespace Application.Features.Waitlist.Dto
{
    public class CreateWaitlistDto : IWaitlistDto
    {
        public string Status { get; set; }
        public string UserId { get; set; }


    }
}
