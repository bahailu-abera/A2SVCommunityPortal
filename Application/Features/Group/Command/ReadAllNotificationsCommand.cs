using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.Group.Command;

public class ReadAllNotificationsCommand : IRequest<CommonResponse<Unit>>
{
    public string UserId { get; set; }
}

public class ReadAllNotificationsCommandHandler : IRequestHandler<ReadAllNotificationsCommand, CommonResponse<Unit>>
{
    private readonly IUnitOfWork _unitOfWork;

    public ReadAllNotificationsCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CommonResponse<Unit>> Handle(ReadAllNotificationsCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.NotificationRepo.MarkAsRead(request.UserId);
        return CommonResponse<Unit>.Success(new Unit());
    }
}