using Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain;

namespace Persistence.Repositories
{
    public class StandingRepository : GenericRepository<Standing>, IStandingRepository
    {
        private readonly AppDbContext _dbContext;
        public StandingRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Standing>> GetStandingsByContestAsync(long contestId)
        {
            return await _dbContext.Standings
                .Where(s => s.ContestId == contestId)
                .ToListAsync();
        }

        public async Task<List<Standing>> GetStandingsByUserId(string userId)
        {
            return await _dbContext.Set<Standing>()
                .Include(s => s.User)
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }
    }
}