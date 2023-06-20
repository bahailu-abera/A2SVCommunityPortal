using Domain;

namespace Application.Contracts.Persistence
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        public Task<List<Notification>> GetUnreadNotifications(string userId);
        public Task MarkAsRead(string userId);
    }
}
