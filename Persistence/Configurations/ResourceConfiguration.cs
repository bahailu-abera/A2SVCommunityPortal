using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.HasData(
                new Resource
                {
                    Id = 1,
                    Title = "C#",
                    // markdown Contnet here
                    Content =
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                    TopicId = 1
                },
                new Resource
                {
                    Id = 2,
                    Title = "C#",
                    // markdown Contnet here
                    Content =
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                    TopicId = 1
                },
                new Resource
                {
                    Id = 3,
                    Title = "C#",
                    // markdown Contnet here
                    Content =
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                    TopicId = 1
                }
            );
        }
    }
}
