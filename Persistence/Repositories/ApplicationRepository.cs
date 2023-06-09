using Application.Contracts.Persistence;
using Domain;
namespace Persistence.Repositories
{

    // ITaskRepository.cs
    public class ApplicationRepository : GenericRepository<ApplicationEntity>, IApplicationRepository
    {
        private readonly AppDbContext _dbContext;

        public ApplicationRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}