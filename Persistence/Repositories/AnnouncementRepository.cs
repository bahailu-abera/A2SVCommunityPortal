using Application.Contracts.Persistence;

using Domain;

namespace Persistence.Repositories
{
    internal class AnnouncementRepository : GenericRepository<Announcement>, IAnnouncementRepository
    {
        public AnnouncementRepository(AppDbContext dbContext)
            : base(dbContext) { }
    }
}
