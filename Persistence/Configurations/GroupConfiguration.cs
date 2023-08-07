using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{

    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.HasData(

    new Group
    {
        Id = 1,
        Name = "Group A",
        Capacity = 50,
        MembersCount = 0,
        TelegramLink = "https://t.me/group_a",
        DivisionId = 1,
        Members = new List<UserProfile>()
    },

    new Group
    {
        Id = 2,
        Name = "Group B",
        Capacity = 30,
        MembersCount = 0,
        TelegramLink = "https://t.me/group_b",
        DivisionId = 2,
        Members = new List<UserProfile>()
    },

    new Group
    {
        Id = 3,
        Name = "Group C",
        Capacity = 40,
        MembersCount = 0,
        TelegramLink = "https://t.me/group_c",
        DivisionId = 1,
        Members = new List<UserProfile>()
    },

    new Group
    {
        Id = 4,
        Name = "Group D",
        Capacity = 25,
        MembersCount = 0,
        TelegramLink = "https://t.me/group_d",
        DivisionId = 3,
        Members = new List<UserProfile>()
    },

    new Group
    {
        Id = 5,
        Name = "Group E",
        Capacity = 20,
        MembersCount = 0,
        TelegramLink = "https://t.me/group_e",
        DivisionId = 2,
        Members = new List<UserProfile>()
    }

    );
        }
    }
}