using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    public class DivisionRepository : GenericRepository<Division>, IDivisionRepository
    {
        private readonly AppDbContext _context;

        public DivisionRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _context = dbContext;
        }
    }
}
