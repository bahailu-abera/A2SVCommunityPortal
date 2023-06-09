using Application.Contracts.Persistence;
using Domain;
namespace Persistence.Repositories
{

    // ITaskRepository.cs
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        private readonly AppDbContext _dbContext;

        public NotificationRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}