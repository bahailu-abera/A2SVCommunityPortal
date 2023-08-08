namespace Application.Features.Auth.Dtos
{
    public class RegisterUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CodeforcesHandle { get; set; }
        public string TelegramUsername { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
