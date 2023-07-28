using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;

using Domain.Common;

using MediatR;

namespace Application.Features.Group.Command
{
    public class AddMembersCommand : IRequest<CommonResponse<Unit>>
    {
        public AddMembersDto AddMembersDto { get; set; }
    }

    public class AddMembersCommandHandler : IRequestHandler<AddMembersCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddMembersCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            AddMembersCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new AddMembersDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.AddMembersDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            bool flag = true;

            var group = await _unitOfWork.GroupRepository.GetByIdAsync(
                request.AddMembersDto.GroupId
            );

            foreach (string member in request.AddMembersDto.Members)
            {
                var waitlistMember = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(
                    member
                );
                if (waitlistMember == null || waitlistMember.Status != WaitlistStatus.Pending)
                {
                    flag = false;
                    break;
                }
            }

            if (flag)
            {
                foreach (string member in request.AddMembersDto.Members)
                {
                    await _unitOfWork.GroupRepository.AssignGroup(
                        request.AddMembersDto.GroupId,
                        member
                    );

                    // update waitlist status to accepted
                    var waitlistMember =
                        await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(member);
                    waitlistMember.Status = WaitlistStatus.Accepted;
                    _unitOfWork.WaitlistRepository.UpdateAsync(waitlistMember);

                    // Create and save a notification for each member
                    var notification = new Domain.Notification
                    {
                        Title = "New Group Membership",
                        Content =
                            $"Congratulations! You have joined the A2SV community. We are excited to have you on board. You have been assigned to the group '{group.Name}'.  Join the group on Telegram using this link:  '{group.TelegramLink}' . We look forward to your active participation and meaningful interactions within the community. Welcome aboard!",
                        UserId = member
                    };

                    await _unitOfWork.NotificationRepository.AddAsync(notification);
                }

                if (await _unitOfWork.SaveAsync() == 0)
                {
                    return CommonResponse<Unit>.Failure("Error while saving changes");
                }

                return CommonResponse<Unit>.Success(new Unit());
            }
            else
            {
                return CommonResponse<Unit>.Failure(
                    "This user has been added to a group or not in a waitlist"
                );
            }
        }
    }
}
