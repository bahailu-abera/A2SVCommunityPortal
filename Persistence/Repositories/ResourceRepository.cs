using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    public class ResourceRepository : GenericRepository<Resource>, IResourceRepository
    {
        public ResourceRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}
