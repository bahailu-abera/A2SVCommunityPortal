using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class NotificationConfiguration: IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasData(
            new Notification()
            {
                Id = 1,
                Title = "Notification Title 1",
                Content = "Notification Content 1",  
                UserId = "f3ed2dcd-fbb3-4545-85ca-4709c0624818"
            },
            new Notification()
            {
                Id = 2,
                Title = "Notification Title 2",
                Content = "Notification Content 2",  
                UserId = "f3ed2dcd-fbb3-4545-85ca-4709c0624818"
            },
            new Notification()
            {
                Id = 3,
                Title = "Notification Title 3",
                Content = "Notification Content 3",  
                UserId = "f3ed2dcd-fbb3-4545-85ca-4709c0624818"
            });
    }
}