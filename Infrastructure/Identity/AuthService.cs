using System.IdentityModel.Tokens.Jwt;

using Application.Common;
using Application.Contracts.Identity;
using Application.Contracts.Persistence;
using Application.Features.Auth.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly IJwtFactory _jwtFactory;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IJwtFactory jwtFactory,
            IUnitOfWork unitOfWork
        )
        {
            _userManager = userManager;
            _jwtFactory = jwtFactory;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<IdentityResult> ChangePasswordAsync(
            ChangePasswordDto changePasswordDto,
            string UserId
        )
        {
            var user = await _userManager.FindByIdAsync(UserId);

            if (user == null)
            {
                return IdentityResult.Failed(
                    new IdentityError { Code = "user-not-found", Description = "User not found." }
                );
            }

            return await _userManager.ChangePasswordAsync(
                user,
                changePasswordDto.CurrentPassword,
                changePasswordDto.Password
            );
        }

        public async Task<CommonResponse<LoginResponseDto>> LoginAsync(
            LoginUserDto authRequest,
            CancellationToken cancellationToken
        )
        {
            var user = await _userManager.FindByEmailAsync(authRequest.Email);

            if (user == null)
            {
                return new CommonResponse<LoginResponseDto>
                {
                    IsSuccess = false,
                    Message = "Invalid email or password."
                };
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                authRequest.Password,
                false,
                false
            );

            if (!result.Succeeded)
            {
                return new CommonResponse<LoginResponseDto>
                {
                    IsSuccess = false,
                    Message = "Invalid email or password."
                };
            }

            var jwtSecurityToken = await _jwtFactory.GenerateTokenAsync(user);

            return CommonResponse<LoginResponseDto>.Success(
                new LoginResponseDto
                {
                    User = await UserDto.FromUserAsync(
                        user,
                        (await _userManager.GetRolesAsync(user)).FirstOrDefault(),
                        _unitOfWork
                    ),
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
                }
            );
        }

        public async Task<CommonResponse<LoginResponseDto>> RegisterAsync(
            RegisterUserDto registrationRequest,
            CancellationToken cancellationToken
        )
        {
            var existingUser = await _userManager.FindByEmailAsync(registrationRequest.Email);

            if (existingUser != null)
            {
                return new CommonResponse<LoginResponseDto>
                {
                    IsSuccess = false,
                    Message = "User with the same email already exists."
                };
            }

            var user = new AppUser
            {
                Email = registrationRequest.Email,
                UserName = registrationRequest.Email,
                EmailConfirmed = false
            };

            user.UserProfile = new UserProfile
            {
                AppUser = user,
                AppUserId = user.Id,
                FullName = registrationRequest.FullName,
                TelegramUsername = registrationRequest.TelegramUsername,
                PhoneNumber = registrationRequest.PhoneNumber,
                CodeforcesHandle = registrationRequest.CodeforcesHandle
            };

            var result = await _userManager.CreateAsync(user, registrationRequest.Password);

            if (!result.Succeeded)
            {
                return new CommonResponse<LoginResponseDto>
                {
                    IsSuccess = false,
                    Error = result.Errors.Select(x => x.Description).ToList()
                };
            }

            await _userManager.AddToRoleAsync(user, "Student");
            await _userManager.UpdateAsync(user);

            var jwtSecurityToken = await _jwtFactory.GenerateTokenAsync(user);

            return new CommonResponse<LoginResponseDto>
            {
                IsSuccess = true,
                Value = new LoginResponseDto()
                {
                    User = await UserDto.FromUserAsync(
                        user,
                        (await _userManager.GetRolesAsync(user)).FirstOrDefault(),
                        _unitOfWork
                    ),
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
                }
            };
        }
    }
}
