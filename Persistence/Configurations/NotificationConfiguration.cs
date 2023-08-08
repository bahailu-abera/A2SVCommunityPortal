using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasData(
                new Notification()
                {
                    Id = 1,
                    Title = "Notification Title 1",
                    Content = "Notification Content 1",
                    UserId = "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                    DateCreated = DateTime.SpecifyKind(new DateTime(2021, 12, 10), DateTimeKind.Utc)

                },
                new Notification()
                {
                    Id = 2,
                    Title = "Notification Title 2",
                    Content = "Notification Content 2",
                    UserId = "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                    DateCreated = DateTime.SpecifyKind(new DateTime(2021, 12, 10), DateTimeKind.Utc)
                },
                new Notification()
                {
                    Id = 3,
                    Title = "Notification Title 3",
                    Content = "Notification Content 3",
                    UserId = "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                    DateCreated = DateTime.SpecifyKind(new DateTime(2021, 12, 10), DateTimeKind.Utc)
                }
            );
        }
    }
}
