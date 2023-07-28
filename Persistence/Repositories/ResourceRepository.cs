using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    public class ResourceRepository : GenericRepository<Resource>, IResourceRepository
    {
        private readonly AppDbContext _context;

        public ResourceRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _context = dbContext;
        }
    }
}
