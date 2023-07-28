using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;

using Domain.Common;

using MediatR;

namespace Application.Features.Group.Command
{
    public class AutoFillMembersCommand : IRequest<CommonResponse<Unit>>
    {
        public AutoFillMembersDto AutoFillMembersDto { get; set; }
    }

    public class AutoFillMembersCommandHandler
        : IRequestHandler<AutoFillMembersCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AutoFillMembersCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            AutoFillMembersCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new AutoFillMembersDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.AutoFillMembersDto,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var group = await _unitOfWork.GroupRepository.GetByIdAsync(
                request.AutoFillMembersDto.Id
            );

            var waitlists = (await _unitOfWork.WaitlistRepository.GetAllAsync())
                .Where(waitlist => waitlist.Status == WaitlistStatus.Pending)
                .OrderBy(waitlist => waitlist.DateCreated)
                .Take(group.Capacity - group.MembersCount);

            foreach (var waitlist in waitlists)
            {
                await _unitOfWork.GroupRepository.AssignGroup(
                    request.AutoFillMembersDto.Id,
                    waitlist.AppUserId
                );

                // update waitlist status to accepted
                var waitlistMember = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(
                    waitlist.AppUserId
                );
                waitlistMember.Status = WaitlistStatus.Accepted;
                _unitOfWork.WaitlistRepository.UpdateAsync(waitlistMember);

                // Create a notification for the user
                var notification = new Domain.Notification
                {
                    Title = "Group Assignment",
                    Content =
                        $"Congratulations! You have joined the A2SV community. We are excited to have you on board. You have been assigned to the group '{group.Name}'.  Join the group on Telegram using this link:  '{group.TelegramLink}' . We look forward to your active participation and meaningful interactions within the community. Welcome aboard!",
                    // User = await _unitOfWork.AppUserRepo.GetByIdAsync(waitlist.AppUserId),
                    UserId = waitlist.AppUserId
                };

                await _unitOfWork.NotificationRepository.AddAsync(notification);
            }

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(new Unit());
        }
    }
}
