using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class SubStepConfiguration : IEntityTypeConfiguration<SubStep>
    {
        public void Configure(EntityTypeBuilder<SubStep> builder)
        {
            builder.HasData(
                new SubStep()
                {
                    Id = 1,
                    MainStepId = 1,
                    SubStepName = "Register",
                    Description = "Register to the system",
                    Order = 1,
                    ConstraintSpecification = "true"
                },
                new SubStep()
                {
                    Id = 2,
                    MainStepId = 2,
                    SubStepName = "Solve 3 problems",
                    Description =
                        "Solve 3 problems on our platform. You can solve any problem you want.",
                    Order = 1,
                    ConstraintSpecification = "true"
                },
                new SubStep()
                {
                    Id = 3,
                    MainStepId = 2,
                    SubStepName = "Participate in the 2 contests",
                    Description =
                        "Participate in two of our upcoming contests. Contests usually run on Saturday afternoons GMT+3.",
                    Order = 2,
                    ConstraintSpecification = "NumberOfContestsParticipatedIn >= 2"
                },
                new SubStep()
                {
                    Id = 4,
                    MainStepId = 3,
                    SubStepName = "Complete your profile",
                    Description = "Complete your profile with your personal information.",
                    Order = 1,
                    ConstraintSpecification = "IsProfileComplete"
                },
                new SubStep()
                {
                    Id = 5,
                    MainStepId = 3,
                    SubStepName = "Apply to the program",
                    Description = "Apply to the program by clicking the apply button.",
                    Order = 2,
                    ConstraintSpecification = "IsInWaitList"
                },
                new SubStep()
                {
                    Id = 6,
                    MainStepId = 4,
                    SubStepName = "Wait for the results",
                    Description = "Wait for the results to be announced.",
                    Order = 1,
                    ConstraintSpecification = "IsAcceptedInWaitList"
                }
            );
        }
    }
}
