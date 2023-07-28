using Application.Common;
using Application.Features.Auth.Dto;

using Microsoft.AspNetCore.Identity;

namespace Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<CommonResponse<LoginResponseDto>> LoginAsync(
            LoginUserDto authRequest,
            CancellationToken cancellationToken
        );
        Task<CommonResponse<LoginResponseDto>> RegisterAsync(
            RegisterUserDto registrationRequest,
            CancellationToken cancellationToken
        );
        Task<IdentityResult> ChangePasswordAsync(
            ChangePasswordDto changePasswordDto,
            string UserId
        );
    }
}
