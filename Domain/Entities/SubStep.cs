using Domain.Common;

namespace Domain.Entities
{
    public class SubStep : BaseEntity
    {
        public long MainStepId { get; set; }
        public Step MainStep { get; set; }
        public string SubStepName { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public string ConstraintSpecification { get; set; }
    }
}
