using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class QuestionConfig : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder
                .HasMany(g => g.Submissions)
                .WithOne(u => u.Question)
                .HasForeignKey(u => u.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
