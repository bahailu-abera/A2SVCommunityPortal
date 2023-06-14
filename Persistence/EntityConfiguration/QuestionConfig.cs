using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfiguration;

public class QuestionConfig : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.Property(p => p.Name);

        builder.HasOne(p => p.Contest)
            .WithMany()
            .HasForeignKey(p => p.ContestId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
    }
}