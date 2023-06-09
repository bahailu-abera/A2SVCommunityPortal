using Application.Contracts.Persistence;
using Domain;

namespace Persistence.Repositories
{
    public class GroupRepository : GenericRepository<Group>, IGroupRepository
    {
        private readonly AppDbContext _context;
        public GroupRepository(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }
    }
}