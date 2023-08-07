using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class ContestRepository : GenericRepository<Contest>, IContestRepository
    {
        private readonly AppDbContext _dbContext;

        public ContestRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Contest>> GetAllRecentContestAsync()
        {
            var currentDate = DateTime.Now;
            var lastWeekDate = currentDate.AddDays(Contest.ContestStartDayOffset);

            var recentContests = await _dbContext.Contests
                .Where(c => c.Date >= lastWeekDate && c.Date <= currentDate)
                .ToListAsync();

            return recentContests;
        }

        public async Task<IEnumerable<Contest>> GetAllUpcomingContestAsync()
        {
            var currentDate = DateTime.UtcNow;

            return await _dbContext.Contests
                .Where(c => DateTime.SpecifyKind(c.Date, DateTimeKind.Utc) > currentDate)
                .ToListAsync();
        }

        public async Task<Contest> GetContestWithStandingAsync(long id)
        {
            return await _dbContext.Contests
                .Include(c => c.Standings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Contest>> GetAllContestWithStandingAsync()
        {
            return await _dbContext.Contests.Include(c => c.Standings).ToListAsync();
        }

        public Task<List<Contest>> GetAllSortedByTimeAsync()
        {
            return _dbContext.Contests.OrderBy(c => c.Date).ToListAsync();
        }
    }
}
