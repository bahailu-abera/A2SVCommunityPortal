namespace Application.Features.Auth.Dto
{
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
