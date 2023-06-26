namespace Application.Features.Auth.DTOs;

public class RegisterUserDto
{
    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string CodeforcesHandle { get; set; } = null!;
    public string TelegramUsername { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}