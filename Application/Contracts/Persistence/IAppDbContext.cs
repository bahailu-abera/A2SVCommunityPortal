using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application.Contracts.Persistence
{
    public interface IAppDbContext
    {
        DbSet<Contest> Contests { get; }
        DbSet<Notification> Notifications { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
