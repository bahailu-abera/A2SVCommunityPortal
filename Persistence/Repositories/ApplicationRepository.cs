using Application.Contracts.Persistence;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class ApplicationRepository
        : GenericRepository<ApplicationEntity>,
            IApplicationRepository
    {
        public ApplicationRepository(AppDbContext dbContext)
            : base(dbContext) { }
    }
}
