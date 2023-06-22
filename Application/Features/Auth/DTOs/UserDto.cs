using Application.Contracts.Persistence;
using Domain;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Auth.DTOs;

public class UserDto
{
    public string Id { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string ProfilePictureUrl { get; set; } = null!;

    public static async Task<UserDto> FromUserAsync(AppUser user, string role, IUnitOfWork unitOfWork)
    {

        var userProfile = await unitOfWork.UserProfileRepository.GetByUserIdAsync(user.Id); 

        var fullName = userProfile?.FullName;
        var profilePictureUrl = userProfile.ProfilePicture?.Url;

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = role,
            FullName = fullName,
            ProfilePictureUrl = profilePictureUrl
        };
    }
}