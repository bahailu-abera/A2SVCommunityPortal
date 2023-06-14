using Application.Contracts.Persistence;
using Domain;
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
    }
}