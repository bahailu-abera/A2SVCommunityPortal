using Application.Contracts.Persistence;
using Application.Features.Standings.Dto;
using Domain;
using Microsoft.EntityFrameworkCore;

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
            var standings = await _dbContext.Standings
                .Include(s => s.User)
                .Where(s => s.UserId == userId)
                .ToListAsync();
            return standings;
        }

        public int GetStandingsCountByUserId(string userId)
        {
            return _dbContext.Standings.Count(t => t.UserId == userId);
        }
    }
}