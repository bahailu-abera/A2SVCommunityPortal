using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class StepConfig : IEntityTypeConfiguration<Step>
    {
        public void Configure(EntityTypeBuilder<Step> builder)
        {
            builder
                .HasMany(s => s.SubSteps)
                .WithOne(s => s.MainStep)
                .HasForeignKey(s => s.MainStepId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(s => s.Order).IsUnique();

            builder.HasIndex(s => new { s.Id, s.Order }).IsUnique();

            builder.HasData(
                new Step()
                {
                    Id = 1,
                    StepName = "Register",
                    Description = "Register to the system",
                    Order = 1
                },
                new Step()
                {
                    Id = 2,
                    StepName = "Prerequisites",
                    Description = "Complete the prerequisites",
                    Order = 2
                },
                new Step()
                {
                    Id = 3,
                    StepName = "Application",
                    Description = "Apply to the program",
                    Order = 3
                },
                new Step()
                {
                    Id = 4,
                    StepName = "Waitlist",
                    Description = "Wait for the results",
                    Order = 4
                }
            );
        }
    }
}
