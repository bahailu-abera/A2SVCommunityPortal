using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class ResourceTopicsConfiguration : IEntityTypeConfiguration<ResourceTopic>
    {
        public void Configure(EntityTypeBuilder<ResourceTopic> builder)
        {
            builder.HasData(
                new ResourceTopic
                {
                    Id = 1,
                    Title = "C#",
                },
                new ResourceTopic
                {
                    Id = 2,
                    Title = "JavaScript",
                }
                );
        }
    }
}
