using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class ContestConfiguration : IEntityTypeConfiguration<Contest>
    {
        public void Configure(EntityTypeBuilder<Contest> builder)
        {
            var date = DateTime.UtcNow;

            builder.HasData(
                new Contest
                {
                    Id = 1,
                    Title = "A2SV (Remote) Contest 25",
                    Description = "A2SV (Remote) Contest 25 Description",
                    Date = DateTime.SpecifyKind(date.AddHours(-1), DateTimeKind.Utc),
                    Link = "https://codeforces.com/gym/447850",
                    GymId = 447850,
                },
                new Contest
                {
                    Id = 2,
                    Title = "A2SV (Remote) Contest 27",
                    Description = "A2SV (Remote) Contest 27 Description",
                    Date = DateTime.SpecifyKind(date.AddHours(-2), DateTimeKind.Utc),
                    Link = "https://codeforces.com/gym/450159",
                    GymId = 450159,
                }
            );

            builder
                .HasMany(g => g.Questions)
                .WithOne(u => u.Contest)
                .HasForeignKey(u => u.ContestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(g => g.Standings)
                .WithOne(u => u.Contest)
                .HasForeignKey(u => u.ContestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(g => g.Submissions)
                .WithOne(u => u.Contest)
                .HasForeignKey(u => u.ContestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
