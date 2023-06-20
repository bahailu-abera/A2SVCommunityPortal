using Application.Contracts.Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        private readonly AppDbContext _dbContext;

        public NotificationRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Notification>> GetUnreadNotifications(string userId)
        {
            var notifications =
                await _dbContext.Notifications
                    .Where(waitlist => (waitlist.UserId == userId) && (waitlist.IsRead == false))
                    .OrderBy(waitlist => waitlist.DateCreated)
                    .ToListAsync();

            return notifications;
        }

        public async Task MarkAsRead(string userId)
        {
            var notifications = await GetUnreadNotifications(userId);
            foreach (var notification in notifications)
                notification.IsRead = true;
            await _dbContext.SaveChangesAsync();
        }
    }
}