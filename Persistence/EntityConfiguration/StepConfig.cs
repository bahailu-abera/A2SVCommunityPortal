using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfiguration
{
    public class StepConfig : IEntityTypeConfiguration<Step>
    {
        public void Configure(EntityTypeBuilder<Step> builder)
        {
            builder.HasMany(s => s.SubSteps)
                .WithOne(s => s.MainStep)
                .HasForeignKey(s => s.MainStepId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(s => s.Order)
                .IsUnique();

            builder.HasIndex(s => new { s.Id, s.Order })
                .IsUnique();
        }
    }
}
