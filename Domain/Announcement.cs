using Domain.Common;

namespace Domain
{
    public class Announcement : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
