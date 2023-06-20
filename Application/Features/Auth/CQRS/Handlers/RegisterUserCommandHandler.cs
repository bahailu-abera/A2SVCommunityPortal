using Application.Common;
using Application.Contracts.Identity;
using Application.Contracts.Persistence;
using Application.Features.Auth.CQRS.Commands;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.DTOs.Validators;
using MediatR;

namespace Application.Features.Auth.CQRS.Handlers;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, CommonResponse<LoginResponseDto>>
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(IAuthService authService, IUnitOfWork unitOfWork)
    {
        _authService = authService;
        _unitOfWork = unitOfWork;
    }

    public async Task<CommonResponse<LoginResponseDto>> Handle(RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new RegisterUserDtoValidator();
        var validationResult = await validator.ValidateAsync(request.RegisterUserDto, cancellationToken);

        if (!validationResult.IsValid) return CommonResponse<LoginResponseDto>.FailureWithError("Validation failed", validationResult.Errors);
        var codforcesAccountExist = await _unitOfWork.UserProfileRepository.CheckExistingCodeforceAccount(request.RegisterUserDto.Codeforces);

        if (codforcesAccountExist)
        {
            return CommonResponse<LoginResponseDto>.Failure("Codeforces username exists!");
        }

        return await _authService.Register(request.RegisterUserDto, cancellationToken);
    }
}