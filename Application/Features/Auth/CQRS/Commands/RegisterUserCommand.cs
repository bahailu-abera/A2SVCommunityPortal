using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CQRS.Commands;

public class RegisterUserCommand : IRequest<CommonResponse<LoginResponseDto>>
{
    public RegisterUserDto RegisterUserDto { get; set; } = null!;
}