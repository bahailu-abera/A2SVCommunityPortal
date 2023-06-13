using Domain.Common;

namespace Domain
{
    public class SubStep: BaseEntity
    {
        public string SubStepName { get; set; }
        public long MainStepId { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public Step MainStep { get; set; }
    }
}
