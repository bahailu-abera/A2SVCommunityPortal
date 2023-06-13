using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CQRS.Commands;

public class LoginUserCommand : IRequest<CommonResponse<LoginResponseDto>>
{
    public LoginUserDto LoginUserDto { get; set; } = null!;
}