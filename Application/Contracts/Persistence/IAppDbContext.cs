using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application.Contracts.Persistence
{
    public interface IAppDbContext
    {
        DbSet<Contest> Contests { get; }

        DbSet<ApplicationEntity> Applications { get; }

        DbSet<Waitlist> Waitlists { get; }



        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
