using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;
using AutoMapper;
using Domain.Common;
using MediatR;

namespace Application.Features.Group.Command;

public class AutoFillMembersCommand : IRequest<CommonResponse<Unit>>
{
    public AutoFillMembersDto AutoFillMembersDto { get; set; }
}

public class AutoFillMembersCommandHandler : IRequestHandler<AutoFillMembersCommand, CommonResponse<Unit>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AutoFillMembersCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CommonResponse<Unit>> Handle(AutoFillMembersCommand request, CancellationToken cancellationToken)
    {
        var validator = new AutoFillMembersDtoValidator(_unitOfWork);
        var validationResult = await validator.ValidateAsync(request.AutoFillMembersDto, cancellationToken);
        if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

        var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.AutoFillMembersDto.Id);

        var waitlists = (await _unitOfWork.WaitlistRepo.GetAllAsync())
            .Where(waitlist => waitlist.Status == WaitlistStatus.Pending)
            .OrderBy(waitlist => waitlist.DateCreated)

            .Take(group.Capacity - group.MembersCount);

        foreach (var waitlist in waitlists)
        {
            await _unitOfWork.GroupRepo.AssignGroup(request.AutoFillMembersDto.Id, waitlist.AppUserId);

            // update waitlist status to accepted 
            var waitlistMember = await _unitOfWork.WaitlistRepo.GetWaitlistByUserIdAsync(waitlist.AppUserId);
            waitlistMember.Status = WaitlistStatus.Accepted;
            _unitOfWork.WaitlistRepo.UpdateAsync(waitlistMember);

            // Create a notification for the user
            var notification = new Domain.Notification
            {
                Title = "Group Assignment",
                Content = $"Congratulations! You have joined the A2SV community. We are excited to have you on board. You have been assigned to the group '{group.Name}'.  Join the group on Telegram using this link:  '{group.TelegramLink}' . We look forward to your active participation and meaningful interactions within the community. Welcome aboard!",
                // User = await _unitOfWork.AppUserRepo.GetByIdAsync(waitlist.AppUserId),
                UserId = waitlist.AppUserId
            };

            await _unitOfWork.NotificationRepo.AddAsync(notification);
        }

        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<Unit>.Failure("Error while saving changes");

        return CommonResponse<Unit>.Success(new Unit());
    }
}

