using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class StepRepository : GenericRepository<Step>, IStepRepository
    {
        private readonly AppDbContext _dbContext;

        public StepRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Step>> GetAllStepsWithSubStepsAsync()
        {
            return await _dbContext.Steps.Include(s => s.SubSteps).ToListAsync();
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
