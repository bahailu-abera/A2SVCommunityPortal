using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Seed;

namespace Persistence.EntityConfiguration
{
    public class WaitlistConfiguration : IEntityTypeConfiguration<Waitlist>
    {
        public void Configure(EntityTypeBuilder<Waitlist> builder)
        {
            builder.HasData(
                SeedUtil.GetUsers().Take(10).Select((user, index) => new Waitlist
                    {
                        Id = index + 1,
                        AppUserId = user["id"]!,
                        Status = WaitlistStatus.Pending
                    }
                )
            );
        }
    }
}