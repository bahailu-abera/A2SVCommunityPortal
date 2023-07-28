using Domain;

namespace Application.Contracts.Persistence
{
    public interface IGroupRepository : IGenericRepository<Group>
    {
        public Task<List<UserProfile>> GetMembersOfGroup(long groupId);
        public Task<Group> GetGroupByName(string name);
        public Task AssignGroup(long groupId, string userId);
    }
}
