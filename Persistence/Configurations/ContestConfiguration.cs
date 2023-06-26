using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ContestConfiguration : IEntityTypeConfiguration<Contest>
{
    public void Configure(EntityTypeBuilder<Contest> builder)
    {
        builder.HasMany(g => g.Questions)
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