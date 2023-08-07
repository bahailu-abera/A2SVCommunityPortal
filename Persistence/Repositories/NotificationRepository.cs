using Application.Contracts.Persistence;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        private readonly AppDbContext _dbContext;

        public NotificationRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Notification>> GetUnreadNotificationAsync(string userId)
        {
            var notifications = await _dbContext.Notifications
                .Where(waitlist => (waitlist.UserId == userId) && (!waitlist.IsRead))
                .OrderBy(waitlist => waitlist.DateCreated)
                .ToListAsync();

            return notifications;
        }

        public async Task<PaginatedList<Notification>> GetAllNotifications(
            string userId,
            int pageNumber,
            int pageSize
        )
        {
            var notifications = _dbContext.Notifications
                .Where(waitlist => waitlist.UserId == userId)
                .OrderBy(waitlist => waitlist.IsRead ? 1 : 0)
                .ThenBy(waitlist => waitlist.DateCreated);

            int count = notifications.Count();

            var page = notifications.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return new PaginatedList<Notification>(page, count);
        }

        public async Task MarkAsRead(string userId)
        {
            var notifications = await GetUnreadNotificationAsync(userId);
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }
        }
    }
}
