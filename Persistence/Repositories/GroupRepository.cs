using Application.Contracts.Persistence;

using Domain;

using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class GroupRepository : GenericRepository<Group>, IGroupRepository
    {
        private readonly AppDbContext _context;

        public GroupRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<List<UserProfile>> GetMembersOfGroup(long groupId)
        {
            return await _context.UserProfiles.Where(u => u.GroupId == groupId).ToListAsync();
        }

        public async Task<Group> GetGroupByName(string name)
        {
            return await _context.Groups.FirstOrDefaultAsync(
                g => g.Name.ToLower() == name.ToLower()
            );
        }

        public async Task AssignGroup(long groupId, string userId)
        {
            var group = await _context.Groups.FindAsync(groupId);
            group!.MembersCount++;

            var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.AppUserId == userId);
            user!.GroupId = groupId;
        }
    }
}
