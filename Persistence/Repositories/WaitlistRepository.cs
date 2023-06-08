using Application.Contracts.Persistence;
using Domain;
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
    }
}