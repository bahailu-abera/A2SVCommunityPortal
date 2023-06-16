using Application.Contracts.Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{

    // ITaskRepository.cs
    public class WaitlistRepository : GenericRepository<Waitlist>, IWaitlistRepository
    {
        private readonly AppDbContext _dbContext;

        public WaitlistRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Waitlist> GetWaitlistByUserIdAsync(string UserId)
        {
            return await _dbContext.Waitlists.FirstOrDefaultAsync(w => w.UserId == UserId);
        }
    }
}