using Domain.Common;

namespace Domain.Entities
{
    public class ResourceTopic : BaseEntity
    {
        public string Title { get; set; }
        public ICollection<Resource> Resources { get; set; }
    }
}
