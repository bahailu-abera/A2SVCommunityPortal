using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfiguration;

public class SubmissionConfig : IEntityTypeConfiguration<Submission>
{
    public void Configure(EntityTypeBuilder<Submission> builder)
    {

        builder.Property(o => o.Link);
        builder.Property(o => o.When);
        builder.Property(o => o.Verdict);

        builder.HasOne(p => p.Contest)
            .WithMany()
            .HasForeignKey(p => p.ContestId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.Question)
            .WithMany()
            .HasForeignKey(p => p.QuestionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.AppUser)
            .WithMany()
            .HasForeignKey(p => p.AppUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
    }
}