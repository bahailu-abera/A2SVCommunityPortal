using Application.Common;
using Application.Contracts.Identity;
using Application.Features.Auth.CQRS.Commands;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.DTOs.Validators;
using MediatR;

namespace Application.Features.Auth.CQRS.Handlers;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, CommonResponse<LoginResponseDto>>
{
    private readonly IAuthService _authService;

    public LoginUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<CommonResponse<LoginResponseDto>> Handle(LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new LoginUserDtoValidator();
        var validationResult = await validator.ValidateAsync(request.LoginUserDto, cancellationToken);


        if (!validationResult.IsValid) return CommonResponse<LoginResponseDto>.FailureWithError("Validation failed", validationResult.Errors);
        
        return await _authService.Login(request.LoginUserDto, cancellationToken);
    }
}