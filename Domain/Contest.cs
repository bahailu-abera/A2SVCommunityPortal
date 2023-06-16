using Domain.Common;

namespace Domain
{
    public class Contest : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Link { get; set; }
        public ICollection<Standing> Standings { get; set; }
    }
}
