using Domain.Common;

namespace Domain.Entities
{
    public class Group : BaseEntity
    {
        public string Name { get; set; }

        public int Capacity { get; set; }

        public int MembersCount { get; set; } = 0;

        public string TelegramLink { get; set; }

        public Division Division { get; set; }

        public long DivisionId { get; set; }

        public List<UserProfile> Members { get; set; }
    }
}
