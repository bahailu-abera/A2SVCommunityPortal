using Application.Contracts.Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class StepRepository : GenericRepository<Step>, IStepRepository
    {
        public StepRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Step>> GetAllStepsWithSubStepsAsync()
        {
            return await _dbContext.Steps
                .Include(s => s.SubSteps)
                .ToListAsync();
        }

        public async Task<Step> GetByIdWithSubStepsAsync(long id)
        {
            return await _dbContext.Steps
                .Include(s => s.SubSteps)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> IsOrderUnique(int Order)
        {
            return !await _dbContext.Steps.AnyAsync(s => s.Order == Order);
        }
    }
}
