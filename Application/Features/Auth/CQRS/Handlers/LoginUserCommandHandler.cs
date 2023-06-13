using Application.Common;
using Application.Contracts.Identity;
using Application.Features.Auth.CQRS.Commands;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CQRS.Handlers;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, CommonResponse<LoginResponseDto>>
{
    private readonly IAuthService _authService;

    public LoginUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<CommonResponse<LoginResponseDto>> Handle(LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        return _authService.Login(request.LoginUserDto, cancellationToken);
    }
}