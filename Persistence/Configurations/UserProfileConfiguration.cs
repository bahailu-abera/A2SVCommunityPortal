using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Seed;

namespace Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasData(
            new UserProfile
            {
                Id = 1,
                AppUserId = "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                FullName = "Admin",
                TelegramUsername = "a2sv_community_official",
                PhoneNumber = "+251937363056",
                CodeforcesHandle = "a2sv",
            }
        );

        builder.HasData(
            SeedUtil.GetUsers().Select((user, index) =>
                new UserProfile
                {
                    Id = index + 2,
                    AppUserId = user["id"]!,
                    FullName = user["fullname"]!,
                    TelegramUsername = user["telegram"]!,
                    PhoneNumber = user["phone"]!.Replace(" ", ""),
                    CodeforcesHandle = user["codeforces"]!,
                }
            )
        );
    }
}