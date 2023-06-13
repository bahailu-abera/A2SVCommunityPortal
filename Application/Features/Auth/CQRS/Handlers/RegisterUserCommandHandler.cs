using Application.Common;
using Application.Contracts.Identity;
using Application.Features.Auth.CQRS.Commands;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CQRS.Handlers;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, CommonResponse<LoginResponseDto>>
{
    private readonly IAuthService _authService;

    public RegisterUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public Task<CommonResponse<LoginResponseDto>> Handle(RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        return _authService.Register(request.RegisterUserDto, cancellationToken);
    }
}