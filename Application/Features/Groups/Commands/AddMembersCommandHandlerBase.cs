using Application.Contracts.Persistence;

using Domain.Common;
using Domain.Entities;

namespace Application.Features.Groups.Commands
{
    public abstract class AddMembersCommandHandlerBase : IAddMembersCommandHandler
    {
        protected readonly IUnitOfWork _unitOfWork;

        protected AddMembersCommandHandlerBase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AssignGroupAsync(long groupId, string userId)
        {
            await _unitOfWork.GroupRepository.AssignGroupAsync(groupId, userId);
        }

        public async Task NotifyAsync(Group group, string userId)
        {
            var notification = new GroupMembershipNotification(group)
            {
                UserId = userId
            };

            await _unitOfWork.NotificationRepository.AddAsync(notification);
        }

        public async Task UpdateWaitlistAsync(string userId)
        {
            var waitlistMember =
            await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(userId);

            waitlistMember.Status = WaitlistStatus.Accepted;

            _unitOfWork.WaitlistRepository.UpdateAsync(waitlistMember);
        }
    }
}
