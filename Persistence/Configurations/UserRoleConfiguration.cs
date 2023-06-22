using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Seed;

namespace Persistence.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
    {
        builder.HasData(
            new IdentityUserRole<string>
            {
                RoleId = "6123c2c9bf21e81f7ccf9386",
                UserId = "e6c52d57-24b6-4524-be10-eb7bce4d3217"
            }
        );

        builder.HasData(
            SeedUtil.GetUsers().ConvertAll(user => new IdentityUserRole<string>
            {
                // Student
                RoleId = "6123c2b5bf21e81f7ccf9385",
                UserId = user["id"]!
            })
        );
    }
}