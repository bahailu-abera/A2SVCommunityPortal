using Application.Common;
using Application.Contracts.Identity;
using Application.Features.Auth.Dtos;
using Application.Features.Auth.Dtos.Validators;

using MediatR;

namespace Application.Features.Auth.Commands
{
    public class LoginUserCommand : IRequest<CommonResponse<LoginResponseDto>>
    {
        public LoginUserDto LoginUserDto { get; set; } = null!;
    }

    public class LoginUserCommandHandler
        : IRequestHandler<LoginUserCommand, CommonResponse<LoginResponseDto>>
    {
        private readonly IAuthService _authService;

        public LoginUserCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<CommonResponse<LoginResponseDto>> Handle(
            LoginUserCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new LoginUserDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.LoginUserDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<LoginResponseDto>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            return await _authService.LoginAsync(request.LoginUserDto, cancellationToken);
        }
    }
}
