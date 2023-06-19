

namespace Application.Features.Auth.DTOs
{
    public class UserInWaitlistDto
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public DateTime WaitlistCreationDate { get; set; }
    }
}