using Domain.Entities;

namespace Application.Features.Groups.Commands
{
    public interface IAddMembersCommandHandler
    {
        Task AssignGroupAsync(long groupId, string userId);

        Task NotifyAsync(Group group, string userId);

        Task UpdateWaitlistAsync(string userId);
    }
}
