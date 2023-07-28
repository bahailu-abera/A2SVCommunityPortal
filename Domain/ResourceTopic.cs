using Domain.Common;

namespace Domain
{
    public class ResourceTopic : BaseEntity
    {
        public string Title { get; set; }
        public ICollection<Resource> Resources { get; set; }
    }
}
