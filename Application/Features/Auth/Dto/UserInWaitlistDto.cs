#nullable enable
namespace Application.Features.Auth.Dto
{
    public class UserInWaitlistDto
    {
#nullable disable warnings
        public string UserId { get; set; }
        public string FullName { get; set; }
#nullable restore warnings
        public string? ProfilePhotoUrl { get; set; }
        public DateTime WaitlistCreationDate { get; set; }
    }
}
