using Application.Common;
using Application.Features.Auth.DTOs;

namespace Application.Contracts.Identity;

public interface IAuthService
{
    Task<CommonResponse<LoginResponseDto>> Login(LoginUserDto authRequest, CancellationToken cancellationToken);

    Task<CommonResponse<LoginResponseDto>> Register(RegisterUserDto registrationRequest,
        CancellationToken cancellationToken);
}