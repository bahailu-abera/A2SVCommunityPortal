using Domain;
using Application.Contracts.Persistence;

namespace Persistence.Repositories
{
    public class StandingRepository : GenericRepository<Standing>, IStandingRepository
    {
        private readonly AppDbContext _dbContext;
        public StandingRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}