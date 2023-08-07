using Domain.Common;

namespace Domain.Entities
{
    public class Announcement : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
