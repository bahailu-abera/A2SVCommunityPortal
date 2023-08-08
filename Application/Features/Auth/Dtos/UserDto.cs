using Application.Contracts.Persistence;
using Domain.Entities;

namespace Application.Features.Auth.Dtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string ProfilePictureUrl { get; set; }

        public static async Task<UserDto> FromUserAsync(
            AppUser user,
            string role,
            IUnitOfWork unitOfWork
        )
        {
            var userProfile = await unitOfWork.UserProfileRepository.GetByUserIdAsync(user.Id);

            string fullName = userProfile!.FullName;
            string profilePictureUrl = userProfile!.ProfilePicture?.Url;

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                Role = role,
                FullName = fullName,
                ProfilePictureUrl = profilePictureUrl
            };
        }
    }
}
