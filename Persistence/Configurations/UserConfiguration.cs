using System.Text.Json;
using System.Text.Json.Serialization;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Seed;

namespace Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        var hasher = new PasswordHasher<AppUser>();

        builder.HasData(
            SeedUtil.GetUsers().ConvertAll(user =>
                new AppUser
                {
                    Id = user["id"]!,
                    Email = user["email"]!,
                    UserName = user["email"]!,
                    PasswordHash = hasher.HashPassword(null, user["password"]!),
                    EmailConfirmed = true,
                }
            )
        );

        // TODO: Change to A2SV Community email
        builder.HasData(
            new AppUser
            {
                Id = "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                Email = "admin@localhost.com",
                NormalizedEmail = "ADMIN@LOCALHOST.COM",
                UserName = "admin@localhost.com",
                NormalizedUserName = "ADMIN@LOCALHOST.COM",
                PasswordHash = hasher.HashPassword(null, "P@ssword1"),
                EmailConfirmed = true,
            }
        );
    }
}