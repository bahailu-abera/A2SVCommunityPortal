using Application.Contracts.Persistence;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class DivisionRepository : GenericRepository<Division>, IDivisionRepository
    {
        public DivisionRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}
