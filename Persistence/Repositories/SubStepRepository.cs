using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    public class SubStepRepository : GenericRepository<SubStep>, ISubStepRepository
    {
        public SubStepRepository(AppDbContext dbContext)
            : base(dbContext) { }
    }
}
