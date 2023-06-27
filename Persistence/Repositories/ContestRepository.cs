using Application.Contracts.Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{

    // ITaskRepository.cs
    public class ContestRepository : GenericRepository<Contest>, IContestRepository
    {
        private readonly AppDbContext _dbContext;
        public ContestRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Contest>> GetAllRecentContestAsync()
        {
            DateTime currentDate = DateTime.Now;
            DateTime lastWeekDate = currentDate.AddDays(-7);

            var recentContests = await _dbContext.Contests
                .Where(c => c.Date >= lastWeekDate && c.Date <= currentDate)
                .ToListAsync();

            return recentContests;
        }

        public async Task<IEnumerable<Contest>> GetAllUpcomingContestAsync()
        {
            DateTime currentDate = DateTime.UtcNow;

            return await _dbContext.Contests
                .Where(c => DateTime.SpecifyKind(c.Date, DateTimeKind.Utc) > currentDate)
                .ToListAsync();
        }
        public async Task<Contest> GetContestWithStandings(long id)
        {
            return await _dbContext.Contests
                .Include(c => c.Standings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<List<Contest>> GetAllContestWithStandings()
        {
            return await _dbContext.Contests
                .Include(c => c.Standings)
                .ToListAsync();
        }

        public Task<List<Contest>> GetAllSortedByTime()
        {
            return _dbContext.Contests
                .OrderBy(c => c.Date)
                .ToListAsync();
        }
    }
}
