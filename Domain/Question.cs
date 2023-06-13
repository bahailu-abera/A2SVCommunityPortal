using Domain.Common;

namespace Domain
{
    public class Question : BaseEntity
    {
        public string Name { get; set; }
        public long ContestId { get; set; }
        public Contest Contest { get; set; }
    }
}