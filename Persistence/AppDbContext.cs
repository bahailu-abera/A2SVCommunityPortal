using Domain.Common;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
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
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
        public DbSet<Waitlist> Waitlists => Set<Waitlist>();
        public DbSet<UploadedFile> Files => Set<UploadedFile>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Standing> Standings => Set<Standing>();
        public DbSet<Step> Steps => Set<Step>();
        public DbSet<SubStep> SubSteps => Set<SubStep>();
        public DbSet<Submission> Submissions => Set<Submission>();
        public DbSet<Division> Divisions => Set<Division>();
        public DbSet<Resource> Resources => Set<Resource>();
        public DbSet<ResourceTopic> ResourceTopics => Set<ResourceTopic>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
    }
}
