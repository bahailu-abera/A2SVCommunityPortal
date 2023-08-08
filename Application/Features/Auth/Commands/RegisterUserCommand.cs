using Application.Common;
using Application.Contracts.Identity;
using Application.Contracts.Persistence;
using Application.Features.Auth.Dtos;
using Application.Features.Auth.Dtos.Validators;

using MediatR;

namespace Application.Features.Auth.Commands
{
    public class RegisterUserCommand : IRequest<CommonResponse<LoginResponseDto>>
    {
        public RegisterUserDto RegisterUserDto { get; set; }
    }

    public class RegisterUserCommandHandler
        : IRequestHandler<RegisterUserCommand, CommonResponse<LoginResponseDto>>
    {
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserCommandHandler(IAuthService authService, IUnitOfWork unitOfWork)
        {
            _authService = authService;
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<LoginResponseDto>> Handle(
            RegisterUserCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new RegisterUserDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.RegisterUserDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<LoginResponseDto>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            return await _authService.RegisterAsync(request.RegisterUserDto, cancellationToken);
        }
    }
}
