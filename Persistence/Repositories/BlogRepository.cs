using Application.Contracts.Persistence;
using Domain;

namespace Persistence.Repositories
{
    internal class BlogRepository : GenericRepository<Blog>, IBlogRepository
    {
        public BlogRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
