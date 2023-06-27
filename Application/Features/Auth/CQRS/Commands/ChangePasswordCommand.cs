using Application.Common;
using Application.Features.Auth.DTOs;
using MediatR;

namespace Application.Features.Auth.CQRS.Commands;

public class ChangePasswordCommand : IRequest<CommonResponse<Unit>>
{
    public string UserId { init; get; }
    public ChangePasswordDto ChangePasswordDto { init; get; }
}