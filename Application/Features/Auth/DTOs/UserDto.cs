using Domain;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Auth.DTOs;

public class UserDto
{
    public string Id { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;

    public static UserDto FromUser(AppUser user, string role)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = role
        };
    }
}