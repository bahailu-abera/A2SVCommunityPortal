using Domain.Common;
using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        public Task<List<Notification>> GetUnreadNotificationAsync(string userId);
        public Task MarkAsRead(string userId);
        public Task<PaginatedList<Notification>> GetAllNotifications(
            string userId,
            int pageNumber,
            int pageSize
        );
    }
}
