using Domain;

namespace Application.Contracts.Persistence
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        public List<Notification> Get
    }
}
