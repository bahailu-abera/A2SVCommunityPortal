using Domain.Common;

namespace Domain.Entities
{
    public class Division : BaseEntity
    {
        public int Level { get; set; }
        public ICollection<Group> Groups { get; set; }
    }
}
