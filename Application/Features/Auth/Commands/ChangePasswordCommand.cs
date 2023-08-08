using Application.Common;
using Application.Contracts.Identity;
using Application.Features.Auth.Dtos;
using Application.Features.Auth.Dtos.Validators;
using MediatR;

namespace Application.Features.Auth.Commands
{
    public class ChangePasswordCommand : IRequest<CommonResponse<Unit>>
    {
        public string UserId { init; get; }
        public ChangePasswordDto ChangePasswordDto { init; get; }
    }

    public class ChangePasswordCommandHandler
        : IRequestHandler<ChangePasswordCommand, CommonResponse<Unit>>
    {
        private readonly IAuthService _authService;

        public ChangePasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<CommonResponse<Unit>> Handle(
            ChangePasswordCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new ChangePasswordDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.ChangePasswordDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var result = await _authService.ChangePasswordAsync(
                request.ChangePasswordDto,
                request.UserId
            );

            return result.Succeeded
                ? CommonResponse<Unit>.Success(Unit.Value)
                : CommonResponse<Unit>.FailureWithError(
                    "Failed to change password.",
                    result.Errors
                );
        }
    }
}
