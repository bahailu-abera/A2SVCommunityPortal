using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IGroupRepository : IGenericRepository<Group>
    {
        public Task<List<UserProfile>> GetMembersOfGroupAsync(long groupId);

        public Task<Group> GetGroupByNameAsync(string name);

        public Task AssignGroupAsync(long groupId, string userId);
    }
}
