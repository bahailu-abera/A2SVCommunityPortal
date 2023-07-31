using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    public class FileRepository : GenericRepository<UploadedFile>, IFileRepository
    {
        private readonly AppDbContext _dbContext;

        public FileRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
