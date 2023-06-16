using Domain.Common;

namespace Domain
{
    public class Notification : BaseEntity
    {
        public string Content { get; set; }
        public DateTime NotifyTime { get; set; }
        public long UserId { get; set; }
    }
}