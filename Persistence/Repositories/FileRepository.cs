using Application.Contracts.Persistence;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class FileRepository : GenericRepository<UploadedFile>, IFileRepository
    {
        public FileRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}
