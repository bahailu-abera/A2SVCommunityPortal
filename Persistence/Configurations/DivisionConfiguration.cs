using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class DivisionConfiguration : IEntityTypeConfiguration<Division>
    {
        public void Configure(EntityTypeBuilder<Division> builder)
        {
            builder.HasData(
                new Division { Id = 1, Level = 1 },
                new Division { Id = 2, Level = 2 },
                new Division { Id = 3, Level = 3 }
            );
        }
    }
}
