using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IFileRepository : IGenericRepository<UploadedFile> { }
}
