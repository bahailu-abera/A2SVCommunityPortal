using Domain.Common;

namespace Domain.Entities
{
    public class Resource : BaseEntity
    {
        public string Title { get; set; }

        public string Content { get; set; }

        public long TopicId { get; set; }

        public ResourceTopic Topic { get; set; }
    }
}
