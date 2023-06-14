namespace Application.Features.Auth.DTOs;

public class RegisterUserDto
{
    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Codeforces { get; set; } = null!;
    public string Telegram { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}