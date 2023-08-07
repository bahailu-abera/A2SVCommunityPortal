using Application.Contracts.Persistence;
using Domain.Entities;

namespace Persistence.Repositories
{
    internal class AnnouncementRepository : GenericRepository<Announcement>, IAnnouncementRepository
    {
        public AnnouncementRepository(AppDbContext dbContext)
            : base(dbContext) { }
    }
}
