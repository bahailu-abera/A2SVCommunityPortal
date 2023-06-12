using Domain;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeI0finityConversions", true);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                entry.Entity.LastModifiedDate = DateTime.Now;
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.Now;
                }

            }

            return base.SaveChangesAsync(cancellationToken);
        }

        public DbSet<Contest> Contests => Set<Contest>();
        public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
        public DbSet<Waitlist> Waitlists => Set<Waitlist>();
        public DbSet<UploadedFile> Files => Set<UploadedFile>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Standing> Standings => Set<Standing>();
        public DbSet<Submission> Submissions => Set<Submission>();
    }
}

