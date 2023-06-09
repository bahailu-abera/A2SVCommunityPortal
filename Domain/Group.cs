using Domain.Common;

namespace Domain
{
    public class Group : BaseEntity
    {
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}