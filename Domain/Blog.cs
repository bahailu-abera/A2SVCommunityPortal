using Domain.Common;

namespace Domain
{
    public class Blog : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
